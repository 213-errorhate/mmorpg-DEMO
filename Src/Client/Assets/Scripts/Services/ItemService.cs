using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Managers;
using Models;
using Network;
using SkillBridge.Message;
using UnityEngine;

namespace Services
{
    class ItemService : Singleton<ItemService>
    {
        public ItemService() 
        {
            MessageDistributer.Instance.Subscribe<ItemBuyResponse>(OnItemBuy);
            MessageDistributer.Instance.Subscribe<ItemEquipResponse>(OnItemEquip);
        }

        public void Dispose()
        {
            MessageDistributer.Instance.Unsubscribe<ItemBuyResponse>(OnItemBuy);
            MessageDistributer.Instance.Unsubscribe<ItemEquipResponse>(OnItemEquip);
        }

        public void SendItemBuy(int shopId, int shopItemId)
        {
            Debug.Log("ItemBuyRequest");
            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.itemBuy = new ItemBuyRequest();
            message.Request.itemBuy.shopId = shopId;
            message.Request.itemBuy.shopItemId = shopItemId;
            NetClient.Instance.SendMessage(message);
        }

        private void OnItemBuy(object sender, ItemBuyResponse response)
        {
            MessageBox.Show("购买结构" + response.Result + "\n" + response.Errormsg, "购买成功");
        }

        private Item pandingEquip = null;
        private bool isEquip;

        public bool SendItemEquip(Item equip, bool isEquip) 
        {
            Debug.Log("ItemEquipRequest");

            pandingEquip = equip;
            this.isEquip = isEquip;

            NetMessage message = new NetMessage();
            message.Request = new NetMessageRequest();
            message.Request.itemEquip = new ItemEquipRequest();
            message.Request.itemEquip.Slot = (int)equip.equipDefine.Slot;
            message.Request.itemEquip.itemId = equip.Id;
            message.Request.itemEquip.isEquip = isEquip;
            NetClient.Instance.SendMessage(message);
            return true;
        }

        private void OnItemEquip(object sender, ItemEquipResponse response)
        {
            if (response.Result == Result.Success) 
            {
                if (pandingEquip != null) 
                {
                    if (isEquip)
                        EquipManager.Instance.OnEquipItem(pandingEquip);
                    else
                        EquipManager.Instance.OnUnEquipItem(pandingEquip.equipDefine.Slot);
                    pandingEquip = null;
                }
            }
        }
    }
}
