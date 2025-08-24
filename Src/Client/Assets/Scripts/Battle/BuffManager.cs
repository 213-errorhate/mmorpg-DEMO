using Common.Data;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle
{
    public class BuffManager
    {
        private Creature Owner;

        public Dictionary<int,Buff> Buffs = new Dictionary<int,Buff>();

        public BuffManager(Creature owner)
        {
            Owner = owner;
        }

        internal Buff AddBuff(int buffId, int buffType, int casterId)
        {
            BuffDefine define;
            if (DataManager.Instance.Buffs.TryGetValue(buffType, out define))
            {
                Buff buff = new Buff(Owner, buffId, define, casterId);
                Buffs.Add(buffId, buff);
                return buff;
            }
            return null;
        }

        internal Buff RemoveBuff(int buffId)
        {
            Buff buff;
            if (Buffs.TryGetValue(buffId, out buff))
            {
                buff.OnRemove();
                Buffs.Remove(buffId);
                return buff;
            }
            return null;
        }

        public void OnUpdate(float delta)
        {
            List<Buff> needBuffs = new List<Buff>();
            foreach (var kv in Buffs)
            {
                kv.Value.OnUpdate(delta);
                if (kv.Value.Stoped)
                {
                    needBuffs.Add(kv.Value);
                }
            }

            foreach (var buff in needBuffs)
            {
                Owner.RemoveBuff(buff.Id);
            }
        }
    }
}
