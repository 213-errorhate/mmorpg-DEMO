using Common.Data;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Models
{
    public class Item
    {
        public int Id;
        public int Count;
        public ItemDefine itemDefine;
        public EquipDefine equipDefine;
        public Item(NItemInfo item) :
            this(item.Id, item.Count)
        { }
        public Item(int id,int count) 
        {
            Id = id;
            Count = count;
            DataManager.Instance.Items.TryGetValue(Id, out itemDefine);
            DataManager.Instance.Equips.TryGetValue(Id, out equipDefine);
        }

        public override string ToString()
        {
            return string.Format("Id:{0},Count:{1}", Id, Count);
        }
    }
}
