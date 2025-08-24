using Battle;
using Common;
using Common.Data;
using GameServer.Entities;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Battle
{
    class Buff
    {
        private int Id;
        private Creature Owner;
        private BuffDefine Define;
        private BattleContext Context;

        private float time = 0;
        private int hit;

        public bool Stoped;

        public Buff(int id, Creature owner, BuffDefine define, BattleContext context)
        {
            Id = id;
            Owner = owner;
            Define = define;
            Context = context;

            OnAdd();
        }

        private void OnAdd()
        {
            if (Define.Effect != Common.Battle.BuffEffect.None)
            {
                Owner.EffectMgr.AddBuffeffect(Define.Effect);
            }

            AddAttr();

            NBuffInfo buff = new NBuffInfo()
            {
                buffId = Id,
                buffType = Define.ID,
                casterId = Context.Caster.entityId,
                ownerId = Owner.entityId,
                Action = BuffAction.Add,
            };
            Context.Battle.AddBuffAction(buff);
        }

        private void OnRemove()
        {
            RemoveAttr();
            Stoped = true;
            if (Define.Effect != Common.Battle.BuffEffect.None)
            {
                Owner.EffectMgr.RemoveBuffeffect(Define.Effect);
            }
            NBuffInfo buff = new NBuffInfo()
            {
                buffId = Id,
                buffType = Define.ID,
                casterId = Context.Caster.entityId,
                ownerId = Owner.entityId,
                Action = BuffAction.Remove,
            };
            Context.Battle.AddBuffAction(buff);
        }

        private void AddAttr()
        {
            if (Define.DEFRatio != 0)
            {
                Owner.Attributes.Buff.DEF += Owner.Attributes.Basic.DEF * Define.DEFRatio;
                Owner.Attributes.InitFinalAttrbutes();
            }
            if (Define.ADFactor != 0)
            {
                Owner.Attributes.Buff.AD += Owner.Attributes.Basic.AD * Define.ADFactor;
                Owner.Attributes.InitFinalAttrbutes();
            }
        }

        private void RemoveAttr()
        {
            if (Define.DEFRatio != 0)
            {
                Owner.Attributes.Buff.DEF -= Owner.Attributes.Basic.DEF * Define.DEFRatio;
                Owner.Attributes.InitFinalAttrbutes();
            }
            if (Define.ADFactor != 0)
            {
                Owner.Attributes.Buff.AD -= Owner.Attributes.Basic.AD * Define.ADFactor;
                Owner.Attributes.InitFinalAttrbutes();
            }
        }

        internal void Update()
        {
            if (Stoped) return;

            time += Time.deltaTime;

            if (Define.Interval > 0)
            {//带有间隔时间
                if (time > Define.Interval * (hit + 1))
                {
                    DoBuffDamege();
                }
            }

            if (time > Define.Duration)
            {
                OnRemove();
            }
        }

        private void DoBuffDamege()
        {
            hit++;

            NDamageInfo damage = CalcBuffDamage(Context.Caster);
            Log.InfoFormat("Buff[{0}].DoBuffDamage Damage:{1} Crit:{2}", Define.Name, damage.Damage, damage.Crit);
            Owner.DoDamage(damage, Context.Caster);

            NBuffInfo buff = new NBuffInfo()
            {
                buffId = Id,
                buffType = Define.ID,
                casterId = Context.Caster.entityId,
                ownerId = Owner.entityId,
                Action = BuffAction.Hit,
                Damage = damage
            };
            Context.Battle.AddBuffAction(buff);
        }

        private NDamageInfo CalcBuffDamage(Creature caster)
        {
            float ad = Define.AD + caster.Attributes.AD * Define.ADFactor;
            float ap = Define.AP + caster.Attributes.AP * Define.APFactor;

            float addmg = ad * (1 - Owner.Attributes.DEF / (Owner.Attributes.DEF + 100));
            float apdmg = ap * (1 - Owner.Attributes.MDEF / (Owner.Attributes.MDEF + 100));

            float final = addmg + apdmg;

            NDamageInfo damage = new NDamageInfo();
            damage.entityId = Owner.entityId;
            damage.Damage = Math.Max(1, (int)final);
            return damage;
        }
    }
}
