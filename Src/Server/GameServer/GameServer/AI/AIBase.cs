using Battle;
using Common.Battle;
using GameServer.Entities;
using Models;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.AI
{
    internal class AIBase
    {
        public Creature Target;
        protected Monster owner;

        private Skill normalSkill;

        public AIBase(Monster owner)
        {
            this.owner = owner;
            normalSkill = owner.SkillMgr.NormalSkill;
        }

        internal void Update()
        {
            if (owner.BattleState == Common.Battle.BattleState.InBattle)
            {
                UpdateBattle();
            }
        }

        private void UpdateBattle()
        {
            if (Target == null)
            {
                owner.BattleState = Common.Battle.BattleState.Idle;
                return;
            }

            if (!TryCastSkill())
            {
                if (!TryCastNormal())
                {
                    FollowTarget();
                }
            }
        }

        private bool TryCastSkill()
        {
            if (Target != null)
            {
                BattleContext context = new BattleContext(owner.Map.Battle)
                {
                    Target = Target,
                    Caster = owner,
                };
                Skill skill = owner.FindSkill(context,SkillType.Skill);
                if (skill != null)
                {
                    owner.CastSkill(context, skill.Define.ID);
                    return true;
                }
            }
            return false;
        }

        private bool TryCastNormal()
        {
            if (Target != null)
            {
                BattleContext context = new BattleContext(owner.Map.Battle)
                {
                    Target = Target,
                    Caster = owner,
                };
                var result = normalSkill.CanCast(context);
                if (result == SkillResult.Ok)
                {
                    owner.CastSkill(context, normalSkill.Define.ID);
                    return true;
                }
                if (result == SkillResult.Casting)
                {
                    return true;
                }
                if (result == SkillResult.OutOfRange)
                {
                    return false;
                }
            }
            return false;
        }

        private void FollowTarget()
        {
            int distance = owner.Distance(Target);
            if (distance > normalSkill.Define.CastRange - 50)
            {
                owner.MoveTo(Target.Position);
            }
            else
            {
                owner.StopMove();
            }
        }

        internal void OnDamage(NDamageInfo damage, Creature source)
        {
            if (source != null)
            {
                Target = source;
            }
        }
    }
}
