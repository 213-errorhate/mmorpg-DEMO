using Common;
using Common.Battle;
using Common.Data;
using Entities;
using Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Battle
{
    public class Skill
    {
        public NSkillInfo Info;
        public Creature Owner;
        public Creature Target;
        public SkillDefine Define;

        private float cd = 0;

        private float castTime = 0;
        private float skillTime;
        public bool IsCasting = false;
        public int Hit;
        public NVector3 TargetPosition;
        private SkillStatus Status;

        Dictionary<int, List<NDamageInfo>> HitMap = new Dictionary<int, List<NDamageInfo>>();
        List<Bullet> Bullets = new List<Bullet>(); 

        public float CD 
        {
            get { return cd; }
        }

        public Skill(NSkillInfo info, Creature owner) 
        {
            Info = info;
            Owner = owner;
            Define = DataManager.Instance.Skills[Owner.Define.TID][Info.Id];
            cd = 0;
        }

        public SkillResult CanCast(Creature target)
        {
            if (Define.CastTarget == TargetType.Target)
            {
                if (target == null || target == Owner)
                    return SkillResult.InvalidTarget;

                int distance = Owner.Distance(target);
                if(distance > Define.CastRange)
                    return SkillResult.OutOfRange;
            }

            if (Define.CastTarget == TargetType.Position && BattleManager.Instance.CurrentPosition == null)
            {
                return SkillResult.InvalidTarget;
            }

            if (Owner.Attributes.MP < Define.MPCost)
            {
                return SkillResult.OutOfMp;
            }

            if (cd > 0)
            {
                return SkillResult.CoolDown;
            }
            return SkillResult.Ok;
        }

        public void BeginCast(Creature target, NVector3 pos)
        {
            IsCasting = true;
            castTime = 0;
            skillTime = 0;
            Hit = 0;
            cd = Define.CD;
            Target = target;
            TargetPosition = pos;
            Owner.PlayAnim(Define.SkillAnim);
            Bullets.Clear();
            HitMap.Clear();

            if (Define.CastTarget == TargetType.Position)
            {
                Owner.FaceTo(TargetPosition.ToVector3Int());
            }
            else if (Define.CastTarget == TargetType.Target)
            {
                Owner.FaceTo(Target.position);
            }

            if (Define.CastTime > 0)
            {
                Status = SkillStatus.Casting;
            }
            else
            {
                StartSkill();
            }
        }

        private void StartSkill()
        {
            Status = SkillStatus.Running;
            if (!string.IsNullOrEmpty(Define.AOEEffect))
            {
                if (Define.CastTarget == TargetType.Position)
                    Owner.PlayEffect(EffectType.Positon, Define.AOEEffect, TargetPosition);
                if (Define.CastTarget == TargetType.Target)
                    Owner.PlayEffect(EffectType.Positon, Define.AOEEffect, Target);
                if (Define.CastTarget == TargetType.Self)
                    Owner.PlayEffect(EffectType.Positon, Define.AOEEffect, Owner);
            }
        }

        public void OnUpdate(float delta)
        {
            UpdateCD(delta);
            if (Status == SkillStatus.Casting)
                UpdateCasting();
            else if (Status == SkillStatus.Running)
                UpdateSkill();
        }

        private void UpdateCasting()
        {
            if (castTime < Define.CastTime)
            {
                castTime += Time.deltaTime;
            }
            else
            {
                castTime = 0;
                StartSkill();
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
                    IsCasting = false;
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
                        IsCasting = false;
                        Debug.LogFormat("Skill[{0}].UpdateSkill Finish", Define.ID);
                    }
                }

                if(Define.Bullet)
                {
                    bool finish = true;
                    foreach (Bullet bullet in Bullets)
                    {
                        bullet.Update();
                        if(!bullet.Stoped) finish = false;
                    }

                    if (finish && Hit >= Define.HitTimes.Count)
                    {
                        Status = SkillStatus.None;
                        IsCasting = false;
                        Log.InfoFormat("Skill[{0}].UpdateSkill Finsh", Define.Name);
                    }
                }
            }
        }

        private void DoHit()
        {
            if (Define.Bullet)
            {
                CastBullet();
            }
            else
            {
                DoHitDamages(Hit);
            }
            Hit++;
        }



        internal void DoHit(NSkillHitInfo hit)
        {
            if (hit.isBullet || !Define.Bullet)
            {
                DoHit(hit.hitId, hit.Damages);
            }
        }

        internal void DoHit(int hitId, List<NDamageInfo> damages)
        {
            if (hitId > Hit)
                HitMap[hitId] = damages;
            else
                DoHitDamages(damages);
        }

        private void DoHitDamages(List<NDamageInfo> damages)
        {
            foreach (var dmg in damages)
            {
                Creature target = EntityManager.Instance.GetEntity(dmg.entityId) as Creature;
                if (target == null) continue;
                target.DoDamage(dmg, true);

                if (!string.IsNullOrWhiteSpace(Define.HitEffect))
                {
                    target.PlayEffect(EffectType.Hit, Define.HitEffect, target);
                }
            }
        }

        public void DoHitDamages(int hit)
        {
            List<NDamageInfo> damages;
            if (HitMap.TryGetValue(hit, out damages))
            {
                DoHitDamages(damages);
            }
        }

        private void CastBullet()
        {
            Bullet bullet = new Bullet(this);
            Debug.LogFormat("Skill[{0}].CastBullet[{1}] Target:{2}", Define.ID, bullet, Define.CastTarget);
            Bullets.Add(bullet);
            Owner.PlayEffect(EffectType.Bullet, Define.BulletResource, Target, bullet.duration);
        }

        private void UpdateCD(float delta)
        {
            if (cd > 0)
            {
                cd -= delta;
            }
            if (cd < 0)
                cd = 0;
        }
    }
}
