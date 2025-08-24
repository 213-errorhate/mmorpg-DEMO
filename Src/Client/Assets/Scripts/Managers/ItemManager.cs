using Models;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Common.Data;

namespace Managers
{
    class ItemManager : Singleton<ItemManager>
    {
        public Dictionary<int, Item> Items = new Dictionary<int, Item>();

        internal void Init(List<NItemInfo> items) 
        {
            foreach (var info in items) 
            {
                Item item = new Item(info);
                if (!Items.ContainsKey(item.Id))
                    Items.Add(item.Id, item);

                Debug.LogFormat("ItemManager:Init{0}", item);
            }
        }

        public ItemDefine GetItem(int itemId) 
        {

            return null;
        }

        public bool OnItemNotify(NStatus status) 
        {
            if (status.Action == StatusAction.Add)
                AddItem(status.Id, status.Value);
            if (status.Action == StatusAction.Delete)
                RemoveItem(status.Id, status.Value);
            return true;
        }

        public void AddItem(int itemId, int count) 
        {
            Item item = null;
            if (Items.TryGetValue(itemId, out item))
            {
                item.Count += count;
            }
            else 
            {
                item = new Item(itemId, count);
                Items.Add(itemId, item);
            }
            BagManager.Instance.AddItem(itemId, count);
        }

        private void RemoveItem(int itemId, int count) 
        {
            if (Items.ContainsKey(itemId))
                return;
            Item item = Items[itemId];
            if (item.Count < count)
                return;
            item.Count -= count;

            BagManager.Instance.RemoveItem(itemId, count);
        }

        public bool UseItem(int itemId) 
        {
            return false;
        }

        public bool UseItem(ItemDefine item) 
        {
            return false;
        }
    }
}
