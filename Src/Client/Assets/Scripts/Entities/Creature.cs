using Battle;
using Candlelight.ColorTween;
using Common.Battle;
using Common.Data;
using Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Entities
{
    public class Creature : Entity
    {
        public NCharacterInfo Info;
        public CharacterDefine Define;
        public Attributes Attributes;
        public SkillManager SkillMgr;
        public BuffManager BuffMgr;
        public EffectManager EffectMgr;

        public Action<Buff> OnBuffAdd;
        public Action<Buff> OnBuffRemove;

        bool battleState = false;
        public bool BattleStats 
        {
            get { return battleState; }
            set 
            {
                if (battleState != value)
                {
                    battleState = value;
                    SetStandby(value);
                }
            }
        }

        public int Id 
        {
            get { return Info.Id; }
        }
        public Skill CastringSkill = null;
        public string Name 
        {
            get 
            {
                if (Info.Type == CharacterType.Player)
                    return Info.Name;
                else
                    return Define.Name;
            }
        }

        public bool IsPlayer 
        {
            get { return Info.Type == CharacterType.Player; }
        }

        public bool IsCurrentPlayer 
        {
            get 
            {
                if (!IsPlayer) return false;
                return Info.Id == Models.User.Instance.CurrentCharacterInfo.Id;
            }
        }

        public Creature(NCharacterInfo info) : base(info.Entity) 
        {
            Init(info);
        }

        public void Init(NCharacterInfo info)
        {
            Info = info;
            Define = DataManager.Instance.Characters[info.ConfigId];
            Attributes = new Attributes();
            Attributes.Init(Define, Info.Level, GetEquips(), Info.attrDynamic);
            SkillMgr = new SkillManager(this);
            BuffMgr = new BuffManager(this);
            EffectMgr = new EffectManager(this);
        }

        public void UpdateInfo(NCharacterInfo info)
        {
            Init(info);
            SetEntityData(info.Entity);
            Info = info;
            Attributes.Init(Define,Info.Level, GetEquips(), Info.attrDynamic);
            SkillMgr.UpdateSkills();
        }

        protected virtual List<EquipDefine> GetEquips()
        {
            return null;
        }

        public void MoveForward() 
        {
            Debug.Log("MoveForward");
            speed = Define.Speed;
        }

        public void MoveBack() 
        {
            Debug.Log("MoveBack");
            speed = -Define.Speed;
        }

        public void Stop() 
        {
            Debug.Log("Stop");
            speed = 0;
        }

        public void SetDirection(Vector3Int direction) 
        {
            Debug.LogFormat("SetDirection:{0}", direction);
            this.direction = direction;
        }

        public void SetPosition(Vector3Int position) 
        {
            Debug.LogFormat("SetPosition:{0}", position);
            this.position = position;
        }

        public void CastSkill(int skillId, Creature target, NVector3 position)
        {
            SetStandby(true);
            Skill skill = SkillMgr.GetSkill(skillId);
            skill.BeginCast(target, position);
        }

        public void PlayAnim(string name)
        {
            if (Controller != null)
                Controller.PlayAnim(name);
        }

        public void SetStandby(bool standby)
        {
            if (Controller != null)
                Controller.SetStandby(standby);
        }

        public override void OnUpdate(float delta)
        {
            base.OnUpdate(delta);

            SkillMgr.OnUpdate(delta);
            BuffMgr.OnUpdate(delta);
        }

        public void DoDamage(NDamageInfo damage, bool playHurt)
        {
            Debug.LogFormat("DoDamage:{0} DAM:{1} CRIT:{2}", damage, damage.Damage, damage.Crit);
            Attributes.HP -= damage.Damage;
            if(playHurt) PlayAnim("Hurt");
            if (Controller != null)
                UIWorldElementManager.Instance.ShowPopupText(PopupType.Damage, Controller.GetTransform().position + GetPopupOffser(), -damage.Damage, damage.Crit);
        }

        internal void DoSkillHit(NSkillHitInfo hit)
        {
            var skill = SkillMgr.GetSkill(hit.skillId);
            skill.DoHit(hit);                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  
        }

        internal int Distance(Creature target)
        {
            return (int)Vector3Int.Distance(position, target.position);
        }

        internal void DoBuffHit(NBuffInfo buff)
        {
            switch (buff.Action)
            {
                case BuffAction.Add:
                    AddBuff(buff.buffId, buff.buffType, buff.casterId);
                    break;
                case BuffAction.Remove:
                    RemoveBuff(buff.buffId);
                    break;
                case BuffAction.Hit:
                    DoDamage(buff.Damage, false);
                    break;
            }
        }

        private void AddBuff(int buffId, int buffType, int casterId)
        {
            Buff buff = BuffMgr.AddBuff(buffId, buffType, casterId);
            if (buff != null && OnBuffAdd != null)
            {
                OnBuffAdd(buff);
            }
        }

        public void RemoveBuff(int buffId)
        {
            Buff buff = BuffMgr.RemoveBuff(buffId);
            if (buff != null && OnBuffRemove != null)
            {
                OnBuffRemove(buff);
            }
        }

        internal void AddBuffEffect(BuffEffect effect)
        {
            EffectMgr.AddBuffEffect(effect);
        }

        internal void RemoveBuffEffect(BuffEffect effect)
        {
            EffectMgr.RemoveBuffEffect(effect);
        }

        internal void FaceTo(Vector3Int position)
        {
            SetDirection(GameObjectTool.WorldToLogic(GameObjectTool.LogicToWorld(position - this.position).normalized));
            UpdateEntityData();
            if (Controller != null)
                Controller.UpdateDirection();
        }

        internal void PlayEffect(EffectType type, string name, Creature target, float duration = 0)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (Controller != null)
                Controller.PlayEffect(type, name, target, duration);
        }

        internal void PlayEffect(EffectType type, string name, NVector3 position)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (Controller != null)
                Controller.PlayEffect(type, name,position,0);
        }

        internal Vector3 GetHitOffser()
        {
            return new Vector3(0f, Define.Height * 0.6f, 0f);
        }

        internal Vector3 GetPopupOffser()
        {
            return new Vector3(0f, Define.Height * 1.05f, 0f);
        }
    }
}
