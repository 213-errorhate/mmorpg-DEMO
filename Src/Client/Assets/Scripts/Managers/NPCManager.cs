using Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Managers
{
    class NPCManager : Singleton<NPCManager>
    {
        public delegate bool NPCAvctionHandler(NPCDefine npc);
        Dictionary<NPCFunction, NPCAvctionHandler> eventMap = new Dictionary<NPCFunction, NPCAvctionHandler>();
        Dictionary<int, Vector3> npcPositions = new Dictionary<int, Vector3>();
        Dictionary<int, int> npcMaps = new Dictionary<int, int>();

        public void RegisterNPCEvent(NPCFunction function, NPCAvctionHandler action) 
        {
            if (!eventMap.ContainsKey(function))
                eventMap[function] = action;
            else
                eventMap[function] += action;
        }

        public NPCDefine GetNPCDefine(int npcID) 
        {
            return DataManager.Instance.NPCs[npcID];
        }

        public Vector3 GetNPCPosition(int npcID)
        {
            return npcPositions[npcID];
        }

        public int GetNPCMapId(int npcID)
        {
            return npcMaps[npcID];
        }

        public bool Interactive(int npcId) 
        {
            if (DataManager.Instance.NPCs.ContainsKey(npcId)) 
            {
                var npc = DataManager.Instance.NPCs[npcId];
                return Interactive(npc);
            }
            return false;
        }

        public bool Interactive(NPCDefine npc)
        {
            if (DoTaskInteractive(npc))
                return true;
            else if (npc.Type == NPCType.Functional)
                return DoFunctionInteractive(npc);
            return false;
        }

        private bool DoTaskInteractive(NPCDefine npc)
        {
            var status = QuestManager.Instance.GetQuestStatusByNpc(npc.ID);
            if (status == NpcQuestStatus.None)
                return false;

            return QuestManager.Instance.OpenNpcQuest(npc.ID);
        }

        private bool DoFunctionInteractive(NPCDefine npc)
        {
            if (npc.Type != NPCType.Functional)
                return false;

            if (!eventMap.ContainsKey(npc.Function))
                return false;

            return eventMap[npc.Function](npc);
        }

        internal void UpdateNpcPosition(int npc, int mapId,Vector3 pos)
        {
            npcPositions[npc] = pos;
            npcMaps[npc] = mapId;
        }
    }
}
