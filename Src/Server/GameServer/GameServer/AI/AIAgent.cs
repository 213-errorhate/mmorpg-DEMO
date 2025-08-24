using Battle;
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
    class AIAgent
    {
        private Monster monster;

        private AIBase ai;

        public AIAgent(Monster monster)
        {
            this.monster = monster;

            string ainame = monster.Define.AI;
            if (string.IsNullOrEmpty(ainame)) ainame = AIMonsterPassive.ID;
            switch (ainame)
            {
                case AIMonsterPassive.ID:
                    ai = new AIMonsterPassive(monster);
                    break;
                case AIBoss.ID:
                    ai = new AIBoss(monster);
                    break;
            }
        }

        internal void Update()
        {
            if (ai != null)
            {
                ai.Update();
            }
        }

        internal void OnDamage(NDamageInfo damage, Creature source)
        {
            if (ai != null)
            {
                ai.OnDamage(damage, source);
            }
        }
    }
}
