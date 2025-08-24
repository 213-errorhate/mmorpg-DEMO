using Battle;
using Entities;
using Services;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Managers
{
    public class BattleManager : Singleton<BattleManager>
    {
        public delegate void TargetChangedHandler(Creature target);
        public event TargetChangedHandler OnTargetChanged;

        private Creature currentTarget;
        public Creature CurrentTarget 
        {
            get { return currentTarget; }
            set 
            {
                SetTarget(value);
            }
        }
        private NVector3 currentPosition;
        public NVector3 CurrentPosition 
        {
            get { return currentPosition; }
            set 
            {
                SetPosition(value);
            }
        }

        public void Init()
        {

        }

        public void SetTarget(Creature target)
        {
            if(currentTarget != target && OnTargetChanged != null)
                OnTargetChanged(target);

            currentTarget = target;
            Debug.LogFormat("BattleManager.SetTarget:[{0}:{1}]", target.Id, target.Name);
        }

        public void SetPosition(NVector3 position)
        {
            currentPosition = position;
            Debug.LogFormat("BattleManager.SetPosition:[{0}]", position);
        }

        public void CastSkill(Skill skill)
        {
            int target = currentTarget != null ? currentTarget.entityId : 0;
            BattleService.Instance.SendSkillCast(skill.Define.ID, skill.Owner.entityId, target, currentPosition);
        }
    }
}
