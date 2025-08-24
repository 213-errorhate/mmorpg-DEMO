using Common.Data;
using Models;
using Services;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Managers
{
    class EquipManager : Singleton<EquipManager>
    {
        public delegate void OnEquipChangeHanler();
        public event OnEquipChangeHanler OnEquipChanged;

        public Item[] Equips = new Item[(int)EquipSlot.SlotMax];
        public byte[] Data;

        public void Init(byte[] data) 
        {
            Data = data;
            ParamEquipData(data);
        }

        public bool Contains(int equipId) 
        {
            for (int i = 0; i < Equips.Length; i++) 
            {
                if (Equips[i] != null && Equips[i].Id == equipId)
                    return true;
            }
            return false;
        }

        public Item GetEquip(EquipSlot equipSlot)
        {
            return Equips[(int)equipSlot];
        }

        unsafe private void ParamEquipData(byte[] data)
        {
            fixed (byte* pt = Data) 
            {
                for (int i = 0; i < Equips.Length; i++)
                {
                    int itemId = *(int*)(pt + i * sizeof(int));
                    if (itemId > 0)
                        Equips[i] = ItemManager.Instance.Items[itemId];
                    else
                        Equips[i] = null;
                }
            }
        }

        unsafe public byte[] GetEquipData() 
        {
            fixed (byte* pt = Data) 
            {
                for (int i = 0; i < (int)EquipSlot.SlotMax; i++) 
                {
                    int* itemId = (int*)(pt + i * sizeof(int));
                    if (Equips[i] != null)
                        *itemId = Equips[i].Id;
                    else
                        *itemId = 0;
                }
            }
            return Data;
        }

        public void EquipItem(Item equip) 
        {
            ItemService.Instance.SendItemEquip(equip, true);
        }

        public void UnEquipItem(Item equip)
        {
            ItemService.Instance.SendItemEquip(equip, false);
        }


        public void OnEquipItem(Item equip) 
        {
            if (Equips[(int)equip.equipDefine.Slot] != null && Equips[(int)equip.equipDefine.Slot].Id == equip.Id)
                return;

            Equips[(int)equip.equipDefine.Slot] = ItemManager.Instance.Items[equip.Id];

            if (OnEquipChanged != null)
                OnEquipChanged();
        }

        public void OnUnEquipItem(EquipSlot slot) 
        {
            if (Equips[(int)slot] != null) 
            {
                Equips[(int)slot] = null;
                if (OnEquipChanged != null)
                    OnEquipChanged();
            }
        }

        public List<EquipDefine> GetEquipedDefines()
        {
            List<EquipDefine> result = new List<EquipDefine>();
            for (int i = 0; i < (int)EquipSlot.SlotMax; i++)
            {
                if (Equips[i] != null)
                    result.Add(Equips[i].equipDefine);
            }
            return result;
    }
}
}
