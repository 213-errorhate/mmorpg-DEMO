using Common.Data;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Battle
{
    public class Buff
    {
        private Creature Owner;
        public int Id;
        public BuffDefine Define;
        public int CasterId;

        internal bool Stoped;
        public float time;

        public Buff(Creature owner, int buffId, BuffDefine define, int casterId)
        {
            Owner = owner;
            Id = buffId;
            Define = define;
            CasterId = casterId;
            OnAdd();
        }

        private void OnAdd()
        {
            Debug.LogFormat("Buff:[{0}]:{1} OnAdd", Id, Define.Name);
            Stoped = false;
            if (Define.Effect != Common.Battle.BuffEffect.None)
            {
                Owner.AddBuffEffect(Define.Effect);
            }
            AddAttr();
        }

        public void OnRemove()
        {
            Debug.LogFormat("Buff:[{0}]:{1} OnRemove", Id, Define.Name);
            Stoped = true;
            if (Define.Effect != Common.Battle.BuffEffect.None)
            {
                Owner.RemoveBuffEffect(Define.Effect);
            }
            RemoveAttr();
        }

        private void AddAttr()
        {
            if (Define.DEFRatio != 0)
                Owner.Attributes.Buff.DEF += Owner.Attributes.Basic.DEF * Define.DEFRatio;
            if (Define.ADFactor != 0)
                Owner.Attributes.Buff.AD += Owner.Attributes.Basic.AD * Define.ADFactor;

            Owner.Attributes.InitFinalAttrbutes();
        }

        private void RemoveAttr()
        {
            if (Define.DEFRatio != 0)
                Owner.Attributes.Buff.DEF -= Owner.Attributes.Basic.DEF * Define.DEFRatio;
            if (Define.ADFactor != 0)
                Owner.Attributes.Buff.AD -= Owner.Attributes.Basic.AD * Define.ADFactor;

            Owner.Attributes.InitFinalAttrbutes();
        }

        internal void OnUpdate(float delta)
        {
            if (Stoped) return;

            time += delta;
            if (time > Define.Duration)
            {
                OnRemove();
            }
        }
    }
}
