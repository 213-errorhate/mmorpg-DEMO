using Battle;
using Common.Battle;
using Common.Data;
using GameServer.Core;
using GameServer.Managers;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Entities
{
    class Creature : Entity
    {

        public int Id { get; set; }
        public string Name { get { return Info.Name; } }
        public NCharacterInfo Info;
        public CharacterDefine Define;
        public Attributes Attributes;
        public SkillManager SkillMgr;
        public BuffManager BuffMgr;
        public EffectManger EffectMgr;

        public bool IsDeath = false;

        public BattleState BattleState;
        public CharacterState State;

        public Creature(CharacterType type, int configId, int level, Vector3Int pos, Vector3Int dir) :
           base(pos, dir)
        {
            Define = DataManager.Instance.Characters[configId];
            Info = new NCharacterInfo();
            Info.Type = type;
            Info.Level = level;
            Info.ConfigId = configId;
            Info.Entity = EntityData;
            Info.EntityId = entityId;
            Info.Name = Define.Name;
            InitSkills();
            InitBuffs();

            Attributes = new Attributes();
            Attributes.Init(Define, Info.Level, GetEquips(), Info.attrDynamic);
            Info.attrDynamic = Attributes.DynamicAttr;
        }

        internal int Distance(Creature target)
        {
            return (int)Vector3Int.Distance(Position, target.Position);
        }

        internal int Distance(Vector3Int position)
        {
            return (int)Vector3Int.Distance(Position, position);
        }

        private void InitSkills()
        {
            SkillMgr = new SkillManager(this);
            Info.Skills.AddRange(SkillMgr.Infos);
        }

        private void InitBuffs()
        {
            BuffMgr = new BuffManager(this);
            EffectMgr = new EffectManger(this);
        }

        public virtual List<EquipDefine> GetEquips()
        {
            return null;
        }

        internal void CastSkill(BattleContext context, int skillId)
        {
            Skill skill = SkillMgr.GetSkill(skillId);
            context.Result = skill.Cast(context);
            if (context.Result == SkillResult.Ok)
            {
                BattleState = BattleState.InBattle;
            }

            if (context.CastSkill == null)
            {
                if (context.Result == SkillResult.Ok)
                {
                    context.CastSkill = new NSkillCastInfo()
                    {
                        casterId = entityId,
                        Target = context.Target.entityId,
                        skillId = skill.Define.ID,
                        Position = new NVector3(),
                        Result = context.Result
                    };
                    context.Battle.AddCastSkillInfo(context.CastSkill);
                }
            }
            else
            {
                context.CastSkill.Result = context.Result;
                context.Battle.AddCastSkillInfo(context.CastSkill);
            }
        }

        internal void DoDamage(NDamageInfo damage, Creature source)
        {
            BattleState = BattleState.InBattle;
            Attributes.HP -= damage.Damage;
            if (Attributes.HP < 0)
            {
                IsDeath = true;
                damage.WillDead = true;
            }
            OnDamaga(damage, source);
        }

        public override void Update()
        {
            SkillMgr.Update();
            BuffMgr.Update();
        }

        internal void AddBuff(BattleContext context, BuffDefine buffDefine)
        {
            BuffMgr.AddBuff(context, buffDefine);
        }

        protected virtual void OnDamaga(NDamageInfo damage, Creature source)
        {

        }
    }
}
