using GameServer.Entities;
using GameServer.Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle
{
    class SkillManager
    {
        private Creature Owner;
        public List<Skill> Skills { get; private set; }
        public List<NSkillInfo> Infos { get; private set; }
        public Skill NormalSkill { get; private set; }
        public SkillManager(Creature owner)
        {
            Owner = owner;
            Skills = new List<Skill>();
            Infos = new List<NSkillInfo>();
            
            InitSkills();
            NormalSkill = Skills[0];
        }

        private void InitSkills()
        {
            Skills.Clear();
            Infos.Clear();
            // 这里从数据库读取当前技能信息，作为扩展作用

            if (!DataManager.Instance.Skills.ContainsKey(Owner.Define.TID))
                return;

            foreach (var define in DataManager.Instance.Skills[Owner.Define.TID])
            {
                NSkillInfo info = new NSkillInfo();
                info.Id = define.Key;
                if (Owner.Info.Level >= define.Value.UnlockLevel)
                {
                    info.Level = 5;
                }
                else
                {
                    info.Level = 1;
                }
                Infos.Add(info);
                Skill skill = new Skill(info, Owner);
                AddSkill(skill);
            }
        }

        public void AddSkill(Skill skill)
        {
            Skills.Add(skill);
        }

        internal Skill GetSkill(int skillId)
        {
            foreach (var skill in Skills)
            {
                if (skill.Define.ID == skillId)
                    return skill;
            }
            return null;
        }

        internal void Update()
        {
            foreach (var skill in Skills)
            {
                skill.Update();
            }
        }
    }
}
