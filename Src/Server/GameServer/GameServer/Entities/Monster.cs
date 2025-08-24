using Battle;
using Common.Battle;
using GameServer.AI;
using GameServer.Core;
using Models;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Entities
{
     class Monster : Creature
    {
        public Map Map;

        AIAgent AI;
        private Vector3Int moveTarget;
        private Vector3 movePosition;

        public Monster(int tid, int level, Vector3Int pos, Vector3Int dir) : base(CharacterType.Monster, tid, level, pos, dir)
        {
            AI = new AIAgent(this);
        }

        public void OnEnterMap(Map map)
        {
            Map = map;
        }

        public override void Update()
        {
            base.Update();
            UpdateMovement();
            AI.Update();
        }

        private void UpdateMovement()
        {
            if (State == CharacterState.Move)
            {
                if (Distance(moveTarget) < 50)
                {
                    StopMove();
                }

                if (Speed > 0)
                {
                    Vector3 dir = Direction;
                    movePosition += dir * Speed * Time.deltaTime / 100f;
                    Position = movePosition;
                }
            }
        }

        public Skill FindSkill(BattleContext context, SkillType type)
        {
            Skill cancast = null;
            foreach (var skill in SkillMgr.Skills)
            {
                if ((skill.Define.Type & type) != skill.Define.Type) continue;

                var result = skill.CanCast(context);
                if (result == SkillResult.Casting)
                    return null;

                if (result == SkillResult.Ok)
                {
                    cancast = skill;
                }
            }
            return cancast;
        }

        protected override void OnDamaga(NDamageInfo damage, Creature source)
        {
            if (AI != null)
            {
                AI.OnDamage(damage, source);
            }
        }

        internal void MoveTo(Vector3Int position)
        {
            if (State == CharacterState.Move)
                return;
            if (State == CharacterState.Idle)
            {
                State = CharacterState.Move;
            }
            if (moveTarget != position)
            {
                moveTarget = position;
                movePosition = Position;

                var dist = (moveTarget - Position);

                Direction = dist.normalized;
                Speed = Define.Speed;

                NEntitySync sync = new NEntitySync();
                sync.Entity = EntityData;
                sync.Event = EntityEvent.MoveFwd;
                sync.Id = entityId;

                Map.UpdateEntity(sync);
            }
        }

        internal void StopMove()
        {
            if (State == CharacterState.Idle)
                return;
            State = CharacterState.Idle;
            moveTarget = Vector3Int.zero;
            Speed = 0;

            NEntitySync sync = new NEntitySync();
            sync.Entity = EntityData;
            sync.Event = EntityEvent.Idle;
            sync.Id = entityId;

            Map.UpdateEntity(sync);
        }
    }
}
