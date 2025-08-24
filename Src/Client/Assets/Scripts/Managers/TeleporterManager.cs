using Common.Data;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Managers
{
    internal class TeleporterManager : Singleton<TeleporterManager>  
    {
        private Dictionary<int, TeleporterDefine> Teleporters = new Dictionary<int, TeleporterDefine>();
        public void Init(Dictionary<int, TeleporterDefine> teleporters) 
        {
            Teleporters = teleporters;
        }

        public Vector3 GetTeleporterPosition(int mapId,int mapToId)
        {
            Vector3 teleportPos = Vector3.zero;
            foreach (var teleport in Teleporters)
            {
                if (teleport.Value.MapID == mapId && teleport.Value.LinkTo != 0 && Teleporters[teleport.Value.LinkTo].MapID == mapToId)
                {
                    teleportPos = GameObjectTool.LogicToWorld(teleport.Value.Position);
                    break;
                }
            }
            return teleportPos;
        }

    }
}
