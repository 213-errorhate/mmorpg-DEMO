using Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Managers
{
    class TestManager : Singleton<TestManager>
    {
        public void Init() 
        {
            NPCManager.Instance.RegisterNPCEvent(NPCFunction.InvokeShop, OnNPCInvokeShop);
            NPCManager.Instance.RegisterNPCEvent(NPCFunction.InvokeInsrance, OnNPCInvokeInsrance);
        }

        private bool OnNPCInvokeShop(NPCDefine npc)
        {
            Debug.LogFormat("TestMaager.OnNPCInvokeShop: NPC:[{0}:{1}] Type:{2} Func:{3}", npc.ID, npc.Name, npc.Type, npc.Function);
            UIShop shop = UIManager.Instance.Show<UIShop>();
            shop.SetShop(DataManager.Instance.Shops[npc.Param]);
            return true;
        }

        private bool OnNPCInvokeInsrance(NPCDefine npc)
        {
            Debug.LogFormat("TestMaager.OnNPCInvokeInsrance: NPC:[{0}:{1}] Type:{2} Func:{3}", npc.ID, npc.Name, npc.Type, npc.Function);
            MessageBox.Show("点击了NPC: " + npc.Name, "NPC对话");
            return true;
        }
    }
}
