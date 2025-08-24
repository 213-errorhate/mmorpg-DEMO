using Common;
using Common.Battle;
using GameServer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Managers
{
    internal class EffectManger
    {
        private Creature Owner;

        private Dictionary<BuffEffect, int> Effects = new Dictionary<BuffEffect, int>();

        public EffectManger(Creature owner)
        {
            Owner = owner;
        }

        internal bool HasEffect(BuffEffect effect)
        {
            if (Effects.TryGetValue(effect, out int val))
            {
                return val > 0;
            }
            return false;
        }

        internal void AddBuffeffect(BuffEffect effect)
        {
            Log.InfoFormat("[{0}].AddEffect {1}", Owner.Name, effect);
            if (!Effects.ContainsKey(effect))
                Effects[effect] = 1;
            else
                Effects[effect]++;
        }

        internal void RemoveBuffeffect(BuffEffect effect)
        {
            Log.InfoFormat("[{0}].RemoveEffect {1}", Owner.Name, effect);
            if (Effects[effect] > 0)
            {
                Effects[effect]--;
            }
        }
    }
}
