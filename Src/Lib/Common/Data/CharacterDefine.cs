using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SkillBridge.Message;

namespace Common.Data
{
    public class CharacterDefine
    {
        public int TID { get; set; }
        public string Name { get; set; }
        public CharacterClass Class { get; set; }
        public string Resource { get; set; }
        public string Description { get; set; }
        public int InitLevel { get; set; }
        public float Height { get; set; }

        //基本属性
        public int Speed { get; set; }

        /// <summary>
        /// 生命
        /// </summary>
        public float MaxHP { get; set; }
        /// <summary>
        /// 法力
        /// </summary>
        public float MaxMP { get; set; }
        /// <summary>
        /// 力量成长
        /// </summary>
        public float GrpwthSTR { get;set; }
        /// <summary>
        /// 智力成长
        /// </summary>
        public float GrpwthINT { get; set; }
        /// <summary>
        /// 敏捷成长
        /// </summary>
        public float GrpwthDEX { get; set; }
        /// <summary>
        /// 力量
        /// </summary>
        public float STR { get; set; }
        /// <summary>
        /// 智力
        /// </summary>
        public float INT { get; set; }
        /// <summary>
        /// 敏捷
        /// </summary>
        public float DEX { get; set; }
        /// <summary>
        /// 物理攻击
        /// </summary>
        public float AD { get; set; }
        /// <summary>
        /// 法术攻击
        /// </summary>
        public float AP { get; set; }
        /// <summary>
        /// 风属性攻击
        /// </summary>
        public float AWI { get; set; }
        /// <summary>
        /// 林属性攻击
        /// </summary>
        public float AWO { get; set; }
        /// <summary>
        /// 火属性攻击
        /// </summary>
        public float AF { get; set; }
        /// <summary>
        /// 山属性攻击
        /// </summary>
        public float AS { get; set; }
        /// <summary>
        /// 物理防御力
        /// </summary>
        public float DEF { get; set; }
        /// <summary>
        /// 法术防御力
        /// </summary>
        public float MDEF { get; set; }
        /// <summary>
        /// 风属性防御力
        /// </summary>
        public float WIDEF { get; set; }
        /// <summary>
        /// 林属性防御力
        /// </summary>
        public float WODEF { get; set; }
        /// <summary>
        /// 火属性防御力
        /// </summary>
        public float FDEF { get; set; }
        /// <summary>
        /// 山属性防御力
        /// </summary>
        public float SDEF { get; set; }
        /// <summary>
        /// 攻击速度
        /// </summary>
        public float SPD { get; set; }
        /// <summary>
        /// 暴击概率
        /// </summary>
        public float CRI { get; set; }

        public string Icon { get; set; }

        public string AI { get; set; }
    }
}
