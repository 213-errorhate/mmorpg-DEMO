using Common;
using Common.Battle;
using Entities;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle
{
    public class EffectManager
    {
        private Creature Owner;

        private Dictionary<BuffEffect, int> Effects = new Dictionary<BuffEffect, int>();

        public EffectManager(Creature owner)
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

        internal void AddBuffEffect(BuffEffect effect)
        {
            Debug.LogFormat("[{0}].AddEffect {1}", Owner.Name, effect);
            if (!Effects.ContainsKey(effect))
                Effects[effect] = 1;
            else
                Effects[effect]++;
        }

        internal void RemoveBuffEffect(BuffEffect effect)
        {
            Debug.LogFormat("[{0}].RemoveEffect {1}", Owner.Name, effect);
            if (Effects[effect] > 0)
            {
                Effects[effect]--;
            }
        }
    }
}
