using Common;
using Common.Battle;
using Common.Data;
using Common.Utils;
using GameServer.Core;
using GameServer.Entities;
using GameServer.Managers;
using Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle
{
    class Skill
    {
        public NSkillInfo Info;
        public Creature Owner;
        public SkillDefine Define;

        public SkillStatus Status;

        private float cd = 0;
        public float CD 
        {
            get { return cd; }
        }

        private float castingTime = 0;
        private float skillTime = 0;
        private int Hit = 0;
        BattleContext Context;

        Vector3Int pos;

        private List<Bullet> Bullets = new List<Bullet>();
        public bool Instant 
        {
            get 
            {
                if(Define.CastTime > 0) return false;
                if(Define.Bullet) return false;
                if(Define.Duration > 0) return false;
                if(Define.HitTimes != null && Define.HitTimes.Count>0) return false;
                return true;
            }
        }

        public Skill(NSkillInfo info, Creature owner) 
        {
            Info = info;
            Owner = owner;
            Define = DataManager.Instance.Skills[owner.Define.TID][Info.Id];
        }

        internal SkillResult CanCast(BattleContext context)
        {
            if (context.Caster is Monster && Define.AOERange > 0)
            {
                int distance = Owner.Distance(context.Target);
                if (distance > Define.CastRange)
                    return SkillResult.OutOfRange;
            }

            if (Status != SkillStatus.None && Define.AOERange == 0)
            {
                return SkillResult.Casting;
            }

            if (Define.CastTarget == TargetType.Target)
            {
                if (context.Target == null || context.Target == Owner)
                    return SkillResult.InvalidTarget;

                int distance = Owner.Distance(context.Target);
                if (distance > Define.CastRange)
                    return SkillResult.OutOfRange;
            }

            if (Define.CastTarget == TargetType.Position)
            {
                if (context.CastSkill.Position == null)
                    return SkillResult.InvalidTarget;
                if (Owner.Distance(context.Position) > Define.CastRange)
                    return SkillResult.OutOfRange;
            }

            if (Owner.Attributes.MP < Define.MPCost)
            {
                return SkillResult.OutOfMp;
            }

            if (cd > 0 && Define.AOERange == 0)
            {
                return SkillResult.CoolDown;
            }
            return SkillResult.Ok;
        }

        internal SkillResult Cast(BattleContext context)
        {
            SkillResult result = CanCast(context);
            if (result == SkillResult.Ok)
            {
                castingTime = 0;
                skillTime = 0;
                cd = Define.CD;
                Context = context;
                Hit = 0;
                Bullets.Clear(); 

                
                AddBuff(Context.Target, TriggerType.SkillCast);
                
                if (Instant)
                {
                    DoHit();
                }
                else
                {
                    if (Define.CastTime > 0)
                        Status = SkillStatus.Casting;
                    else
                        Status = SkillStatus.Running;
                }
            }
            Log.InfoFormat("Skill[{0}].Cast Result:[{1}] Status:[{2}]", Define.Name, result, Status);
            
            return result;
        }

        private void DoHit()
        {
            NSkillHitInfo hitInfo = InitHitInfo(false);

            Log.InfoFormat("Skill[{0}].DoHit[{1}]", Define.Name, Hit++);

            if (Define.Bullet)
            {
                CastBullet(hitInfo);
                return;
            }

            DoHit(hitInfo);
        }

        public void DoHit(NSkillHitInfo hitInfo) 
        {
            Context.Battle.AddHitInfo(hitInfo);
            Log.InfoFormat("Skill[{0}].DoHit[{1}] IsBullet:{2}", Define.ID, hitInfo.hitId, hitInfo.isBullet);

            if (Define.AOERange > 0)
            {
                HitRange(hitInfo);
                return;
            }

            if (Define.CastTarget == TargetType.Target)
            {
                HitTarget(Context.Target, hitInfo);
            }

        }

        private NSkillHitInfo InitHitInfo(bool isBullet)
        {
            NSkillHitInfo hitInfo = new NSkillHitInfo();
            hitInfo.casterId = Context.Caster.entityId;
            hitInfo.skillId = Info.Id;
            hitInfo.isBullet = isBullet;
            hitInfo.hitId = Hit;
            return hitInfo;
        }

        private void CastBullet(NSkillHitInfo hitInfo)
        {
            Context.Battle.AddHitInfo(hitInfo);
            Log.InfoFormat("Skill[{0}].CastBullet[{1}]", Define.Name, Define.BulletResource);

            Bullet bullet = new Bullet(this, Context.Target, hitInfo);
            Bullets.Add(bullet);
        }

        private void HitRange(NSkillHitInfo hit)
        {
            List<Creature> units = SetPos();
            
            foreach (var target in units)
            {
                HitTarget(target, hit);
            }
        }

        private List<Creature> SetPos()
        {
            if (Define.CastTarget == TargetType.Target)
            {
                pos = Context.Target.Position;
            }
            else if (Define.CastTarget == TargetType.Position)
            {
                pos = Context.Position;
            }
            else
            {
                pos = Owner.Position;
            }

            List<Creature> units = Context.Battle.FindUnitsInMapRange(pos, Define.AOERange);
            return units;
        }

        private void HitTarget(Creature target, NSkillHitInfo hit)
        {
            if (Define.CastTarget == TargetType.Self && target != Context.Caster) return;
            else if (target == Context.Caster) return;

            NDamageInfo damage = CalcSkillDamage(Context.Caster, target);
            Log.InfoFormat("Skill[{0}].HitTarget[{1}] Damage:{2} Crit:{3}", Define.Name, target.Name, damage.Damage, damage.Crit);
            target.DoDamage(damage, Context.Caster);
            hit.Damages.Add(damage);

            AddBuff(target, TriggerType.SkillHit);
        }

        public void AddBuff(Creature target, TriggerType trigger)
        {
            if(Define.Buff == null || Define.Buff.Count == 0) return;

            foreach (var buffId in Define.Buff)
            {
                var buffDefine = DataManager.Instance.Buffs[buffId];

                if (buffDefine.Trigger != trigger) continue; // 触发类型不一致

                if (buffDefine.Target == TargetType.Self)
                {
                    Owner.AddBuff(Context, buffDefine);
                }
                else if (buffDefine.Target == TargetType.Target)
                {
                    var con = Context;
                    con.Target = target;
                    target.AddBuff(con, buffDefine);
                }
            }
        }

        /*
        战斗计算公式
        物理伤害=物理攻击或技能原始伤害 * (1-物理防御/(物理防御+100))
        魔法伤害=魔法攻击或技能原始伤害 * (1-魔法防御/(魔法防御+100))
        暴击伤害 = 固定伤害*2
        注：伤害最小值为1.当伤害只小于1的时候取1
        注：最终伤害值在最终取舍时随机浮点5%。 即：最终伤害值*(1-5%)<最终伤害值输出<最终伤害值*(1+5%)
        */
        /// <summary>
        /// 技能伤害计算
        /// </summary>
        /// <param name="caster"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        private NDamageInfo CalcSkillDamage(Creature caster, Creature target)
        {
            float ad = Define.AD + caster.Attributes.AD * Define.ADFactor;
            float ap = Define.AP + caster.Attributes.AP * Define.APFactor;

            float addmg = ad * (1 - target.Attributes.DEF / (target.Attributes.DEF + 100));
            float apdmg = ap * (1 - target.Attributes.MDEF / (target.Attributes.MDEF + 100));

            float final = addmg + apdmg;
            bool isCrit = IsCrit(caster.Attributes.CRI);
            if (isCrit)
                final = final * 2f;//暴击伤害2倍

            //随机浮点
            final = final * (float)MathUtil.Random.NextDouble() * 0.1f - 0.05f;

            NDamageInfo damage = new NDamageInfo();
            damage.entityId = target.entityId;
            damage.Damage = Math.Max(1, (int)final);
            damage.Crit = isCrit;
            return damage;
        }

        private bool IsCrit(float crit)
        {
            return MathUtil.Random.NextDouble() < crit;
        }

        internal void Update()
        {
            UpdateCD();
            if (Status == SkillStatus.Casting)
                UpdateCasting();
            else if (Status == SkillStatus.Running)
                UpdateSkill();
        }

        private void UpdateCasting()
        {
            if (castingTime < Define.CastTime)
            {
                castingTime += Time.deltaTime;
            }
            else
            {
                castingTime = 0;
                Status = SkillStatus.Running;
                Log.InfoFormat("Skill[{0}].UpdateCasting Finish", Define.Name);
            }
        }

        private void UpdateSkill()
        {
            skillTime += Time.deltaTime;

            if (Define.Duration > 0)
            {//持续技能
                if (skillTime > Define.Interval * (Hit + 1))
                {
                    DoHit();
                }

                if (skillTime >= Define.Duration)
                {
                    Status = SkillStatus.None;
                    Log.InfoFormat("Skill[{0}].UpdateSkill Finsh", Define.Name);
                }
            }
            else if (Define.HitTimes != null && Define.HitTimes.Count > 0)
            {
                if (Hit < Define.HitTimes.Count)
                {
                    if (skillTime > Define.HitTimes[Hit])
                    {
                        DoHit();
                    }
                }
                else
                {
                    if (!Define.Bullet)
                    {
                        Status = SkillStatus.None;
                        Log.InfoFormat("Skill[{0}].UpdateSkill Finsh", Define.Name);
                    }
                }
            }

            if (Define.Bullet)
            {
                bool finish = true;
                foreach (Bullet bullet in Bullets)
                {
                    bullet.Update();
                    if (!bullet.Stoped) finish = false;
                }

                if (finish && Hit >= Define.HitTimes.Count)
                {
                    Status = SkillStatus.None;
                    Log.InfoFormat("Skill[{0}].UpdateSkill Finsh", Define.Name);
                }
            }
        }

        private void UpdateCD()
        {
            if (cd > 0)
            {
                cd -= Time.deltaTime;
            }
            if (cd < 0)
            {
                cd = 0;
            }
        }
    }
}
