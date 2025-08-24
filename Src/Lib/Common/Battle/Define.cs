using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Battle
{
    public enum AttributeType
    {
        None = -1,
        /// <summary>
        /// 最大生命
        /// </summary>
        MaxHP = 0,
        /// <summary>
        /// 最大法力
        /// </summary>
        MaxMP = 1,
        /// <summary>
        /// 力量
        /// </summary>
        STR = 2,
        /// <summary>
        /// 智力
        /// </summary>
        INT = 3,
        /// <summary>
        /// 敏捷
        /// </summary>
        DEX = 4,
        /// <summary>
        /// 物理攻击
        /// </summary>
        AD = 5,
        /// <summary>
        /// 法术攻击
        /// </summary>
        AP = 6,
        /// <summary>
        /// 风属性攻击
        /// </summary>
        AWI = 7,
        /// <summary>
        /// 林属性攻击
        /// </summary>
        AWO = 8,
        /// <summary>
        /// 火属性攻击
        /// </summary>
        AF = 9,
        /// <summary>
        /// 山属性攻击
        /// </summary>
        AS = 10,
        /// <summary>
        /// 物理防御
        /// </summary>
        DEF = 11,
        /// <summary>
        /// 法术防御
        /// </summary>
        MDEF = 12,
        /// <summary>
        /// 风属性防御力
        /// </summary>
        WIDEF = 13,
        /// <summary>
        /// 林属性防御力
        /// </summary>
        WODEF = 14,
        /// <summary>
        /// 火属性防御力
        /// </summary>
        FDEF = 15,
        /// <summary>
        /// 山属性防御力
        /// </summary>
        SDEF = 16,
        /// <summary>
        /// 攻击速度
        /// </summary>
        SPD = 17,
        /// <summary>
        /// 暴击概率
        /// </summary>
        CRI = 18,

        MAX

    }

    public enum TargetType
    {
        None = 0,
        Self,
        Target,
        Position
    }

    public enum SkillType
    {
        Alll = -1,
        Normal = 1,
        Skill = 2,
        Passive = 4,
    }

    public enum BuffEffect
    {
        None = 0,
        Stun = 1,//眩晕
        Invincible = 2//无敌
    }

    public enum TriggerType
    {
        None = 0,
        SkillHit,//技能释放时
        SkillCast//技能命中时
    }

    public enum BattleState 
    {
        None = 0,
        Idle,//空闲
        InBattle,//战斗中
    }
}
