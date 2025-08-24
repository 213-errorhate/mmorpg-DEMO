using GameServer.Core;
using GameServer.Entities;
using GameServer.Managers;
using Managers;
using Models;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle
{
     class Battle
    {
        public Map Map;

        /// <summary>
        /// 所有参与战斗的单位
        /// </summary>
        Dictionary<int, Creature> AllUnits = new Dictionary<int, Creature>();

        Queue<NSkillCastInfo> Actions = new Queue<NSkillCastInfo>();

        List<NSkillCastInfo> CastSkills = new List<NSkillCastInfo>();

        List<NSkillHitInfo> Hits = new List<NSkillHitInfo>();

        List<NBuffInfo> BuffActions =  new List<NBuffInfo>(); 

        List<Creature> DeahPool = new List<Creature>();
        public Battle(Map map)
        {
            Map = map;
        }

        internal void ProcessBattleMessage(NetConnection<NetSession> sender, SkillCastRequest request)
        {
            Character character = sender.Session.Character;
            if (request.castInfo != null)
            {
                if (character.entityId != request.castInfo.casterId)
                    return;


                Actions.Enqueue(request.castInfo);

            }
        }

        internal void Update()
        {
            Hits.Clear();
            CastSkills.Clear();
            BuffActions.Clear();
            if (Actions.Count > 0)
            {
                NSkillCastInfo skillCast = Actions.Dequeue();
                ExecuteAction(skillCast);
            }

            UpdateUtils();
            BroadcastHitsMessage();
        }

        public void JoinBattle(Creature unit)
        {
            AllUnits[unit.entityId] = unit;
        }

        public void LeaveBattle(Creature unit)
        {
            AllUnits.Remove(unit.entityId);
        }

        private void ExecuteAction(NSkillCastInfo cast)
        {
            BattleContext context = new BattleContext(this);
            context.Caster = EntityManager.Instance.GetCreature(cast.casterId);
            context.Target = EntityManager.Instance.GetCreature(cast.Target);
            context.Position = cast.Position;
            context.CastSkill = cast;
            if(context.Caster != null)
                JoinBattle(context.Caster);
            if (context.Target != null)
                JoinBattle(context.Target);

            context.Caster.CastSkill(context, cast.skillId);
        }

        private void BroadcastHitsMessage()
        {
            if(Hits.Count == 0 && BuffActions.Count == 0 && CastSkills.Count == 0) return;
            NetMessageResponse message = new NetMessageResponse();
            if (CastSkills.Count > 0)
            {
                message.skillCast = new SkillCastResponse();
                message.skillCast.castInfoes.AddRange(CastSkills);
                message.skillCast.Result = Result.Success;
                message.skillCast.Errormsg = "";
            }

            if (Hits.Count > 0)
            {
                message.skillHit = new SkillHitResponse();
                message.skillHit.Hits.AddRange(Hits);
                message.skillHit.Result = Result.Success;
                message.skillHit.Errormsg = "";
            }
            
            if (BuffActions.Count > 0)
            {
                message.buffRes = new BuffResponse();
                message.buffRes.Buffs.AddRange(BuffActions);
                message.buffRes.Result = Result.Success;
                message.buffRes.Errormsg = "";
            }
            Map.BroadcastBattleResponse(message);
        }

        private void UpdateUtils()
        {
            DeahPool.Clear();
            foreach (var kv in AllUnits)
            {
                kv.Value.Update();
                if (kv.Value.IsDeath)
                    DeahPool.Add(kv.Value);
            }

            foreach (var unit in DeahPool)
            {
                LeaveBattle(unit);
            }
        }

        /// <summary>
        /// 获取范围内的对象
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="range"></param>
        /// <returns></returns>
        internal List<Creature> FindUnitsInRange(Vector3Int pos, int range)
        {
            List<Creature> result = new List<Creature>();
            foreach (var unit in AllUnits)
            {
                if (unit.Value.Distance(pos) < range)
                {
                    result.Add(unit.Value);
                }
            }
            return result;
        }

        internal List<Creature> FindUnitsInMapRange(Vector3Int pos, int range)
        {
            return EntityManager.Instance.GetMapEntitiesInRange<Creature>(Map.ID, pos, range);

        }

        public void AddCastSkillInfo(NSkillCastInfo cast)
        {
            CastSkills.Add(cast);
        }

        public void AddHitInfo(NSkillHitInfo hit)
        {
            Hits.Add(hit);
        }

        internal void AddBuffAction(NBuffInfo buff)
        {
            BuffActions.Add(buff);
        }
    }
}
