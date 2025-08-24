using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle
{
    public class SkillManager
    {
        Creature Owner;
        public List<Skill> Skills { get; set; }

        public SkillManager(Creature owner)
        {
            Owner = owner;
            Skills = new List<Skill>();
            InitSkills();
        }

        private void InitSkills()
        {
            Skills.Clear();
            foreach (var skillInfo in Owner.Info.Skills)
            {
                Skill skill = new Skill(skillInfo, Owner);
                AddSkill(skill);
            }
        }

        public void UpdateSkills()
        {
            foreach (var skillInfo in Owner.Info.Skills)
            {
                Skill skill = GetSkill(skillInfo.Id);
                if (skill != null)
                    skill.Info = skillInfo;
                else
                    AddSkill(skill);
            }
        }

        public void AddSkill(Skill skill)
        {
            Skills.Add(skill);
        }

        public Skill GetSkill(int skillId)
        {
            for (int i = 0; i < Skills.Count; i++)
            {
                if (Skills[i].Define.ID == skillId)
                    return Skills[i];
            }
            return null;
        }

        public void OnUpdate(float delta)
        {
            for (int i = 0; i < Skills.Count; i++)
            {
                Skills[i].OnUpdate(delta);
            }
        }
    }
}
