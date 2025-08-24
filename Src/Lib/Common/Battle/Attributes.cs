using Common.Data;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Common.Battle
{
    public class Attributes
    {
        private AttributeData Initial = new AttributeData();
        private AttributeData Growth = new AttributeData();
        private AttributeData Equip = new AttributeData();
        public AttributeData Basic = new AttributeData();
        public AttributeData Buff = new AttributeData();
        public AttributeData Final = new AttributeData();

        private int Level;
        
        public NAttributeDynamic DynamicAttr;

        public float HP 
        {
            get { return DynamicAttr.Hp; }
            set { DynamicAttr.Hp = (int)Mathf.Min(MaxHP, value); }
        }

        public float MP
        {
            get { return DynamicAttr.Mp; }
            set { DynamicAttr.Mp = (int)Mathf.Min(MaxMP, value); }
        }


        /// <summary>
        /// 生命
        /// </summary>
        public float MaxHP { get { return Final.MaxHP; } }
        /// <summary>
        /// 法力
        /// </summary>
        public float MaxMP { get { return Final.MaxMP; } }
        /// <summary>
        /// 力量
        /// </summary>
        public float STR { get { return Final.STR; } }
        /// <summary>
        /// 智力
        /// </summary>
        public float INT { get { return Final.INT; } }
        /// <summary>
        /// 力量
        /// </summary>
        public float DEX { get { return Final.DEX; } }
        /// <summary>
        /// 物理攻击
        /// </summary>
        public float AD { get { return Final.AD; } }
        /// <summary>
        /// 法术攻击
        /// </summary>
        public float AP { get { return Final.AP; } }
        /// <summary>
        /// 风属性攻击
        /// </summary>
        public float AWI { get { return Final.AWI; } }
        /// <summary>
        /// 林属性攻击
        /// </summary>
        public float AWO { get { return Final.AWO; } }
        /// <summary>
        /// 火属性攻击
        /// </summary>
        public float AF { get { return Final.AF; } }
        /// <summary>
        /// 山属性攻击
        /// </summary>
        public float AS { get { return Final.AS; } }
        /// <summary>
        /// 物理防御
        /// </summary>
        public float DEF { get { return Final.DEF; } }
        /// <summary>
        /// 法术防御
        /// </summary>
        public float MDEF { get { return Final.MDEF; } }
        /// <summary>
        /// 风属性防御
        /// </summary>
        public float WIDEF { get { return Final.WIDEF; } }
        /// <summary>
        /// 林属性防御
        /// </summary>
        public float WODEF { get { return Final.WODEF; } }
        /// <summary>
        /// 火属性防御
        /// </summary>
        public float FDEF { get { return Final.FDEF; } }
        /// <summary>
        /// 山属性防御
        /// </summary>
        public float SDEF { get { return Final.SDEF; } }
        /// <summary>
        /// 攻击速度
        /// </summary>
        public float SPD { get { return Final.SPD; } }
        /// <summary>
        /// 暴击概率
        /// </summary>
        public float CRI { get { return Final.CRI; } }

        /// <summary>
        /// 初始化角色属性
        /// </summary>
        /// <param name="define"></param>
        /// <param name="level"></param>
        /// <param name="equips"></param>
        /// <param name="dynamic"></param>
        public void Init(CharacterDefine define, int level, List<EquipDefine> equips, NAttributeDynamic dynamicAttr)
        {
            DynamicAttr = dynamicAttr;
            
            LoadInitAttribute(Initial, define);
            LoadGrowthAttribute(Growth, define);
            LoadEquipAttributes(Equip, equips);
            Level = level;
            InitBasicAttributes();
            InitSecondaryAttributes();

            InitFinalAttrbutes();
            if (DynamicAttr == null)
            {
                DynamicAttr = new NAttributeDynamic();
                HP = MaxHP;
                MP = MaxMP;
            }
            else
            {
                HP = DynamicAttr.Hp;
                MP = DynamicAttr.Mp;
            }
        }

        /// <summary>
        /// 计算基础属性
        /// </summary>
        public void InitBasicAttributes()
        {
            for (int i = (int)AttributeType.MaxHP; i < (int)AttributeType.MAX; i++)
            {
                Basic.Data[i] = Initial.Data[i];
            }

            for (int i = (int)AttributeType.STR; i <= (int)AttributeType.DEX; i++)
            {
                Basic.Data[i] = Initial.Data[i] + Growth.Data[i] * (Level - 1);//一级属性成长
                Basic.Data[i] += Equip.Data[i];//装备一级属性加成在计算属性前
            }
        }

        private void InitSecondaryAttributes()
        {
            //二级属性成长（包括装备）
            Basic.MaxHP = Basic.STR * 10 + Initial.MaxHP + Equip.MaxHP;
            Basic.MaxMP = Basic.INT * 10 + Initial.MaxMP + Equip.MaxMP;

            Basic.AD = Basic.STR * 5 + Initial.AD + Equip.AD;
            Basic.AP = Basic.INT * 5 + Initial.AP + Equip.AP;
            Basic.AWI = Initial.AWI + Equip.AWI;
            Basic.AWO = Initial.AWO + Equip.AWO;
            Basic.AF = Initial.AF + Equip.AF;
            Basic.AS = Initial.AS + Equip.AS;
            Basic.DEF = Basic.STR * 2 + Basic.DEX * 1 + Initial.DEF + Equip.DEF;
            Basic.MDEF = Basic.INT * 2 + Basic.DEX * 1 + Initial.MDEF + Equip.MDEF;
            Basic.WIDEF = Initial.WIDEF + Equip.WIDEF;
            Basic.WODEF = Initial.WODEF + Equip.WODEF;
            Basic.FDEF = Initial.FDEF + Equip.FDEF;
            Basic.SDEF = Initial.SDEF + Equip.SDEF;
        }

        /// <summary>
        /// 计算最终属性
        /// </summary>
        public void InitFinalAttrbutes()
        {
            for (int i = (int)AttributeType.MaxHP; i < (int)AttributeType.MAX; i++)
            {
                Final.Data[i] = Basic.Data[i] + Buff.Data[i];
            }
        }

        /// <summary>
        /// 初始化初始值
        /// </summary>
        /// <param name="attr"></param>
        /// <param name="define"></param>
        private void LoadInitAttribute(AttributeData attr,CharacterDefine define)
        {
            attr.MaxHP = define.MaxHP;
            attr.MaxMP = define.MaxMP;

            attr.STR = define.STR;
            attr.INT = define.INT;
            attr.DEX = define.DEX;
            attr.AD = define.AD;
            attr.AP = define.AP;
            attr.AWI = define.AWI;
            attr.AWO = define.AWO;
            attr.AF = define.AF;
            attr.AS = define.AS;
            attr.DEF = define.DEF;
            attr.MDEF = define.MDEF;
            attr.WIDEF = define.WIDEF;
            attr.WODEF = define.WODEF;
            attr.FDEF = define.FDEF;
            attr.SDEF = define.SDEF;
            attr.SPD = define.SPD;
            attr.CRI = define.CRI;
        }

        /// <summary>
        /// 加载成长属性
        /// </summary>
        /// <param name="attr"></param>
        /// <param name="define"></param>
        private void LoadGrowthAttribute(AttributeData attr, CharacterDefine define)
        {
            attr.STR = define.GrpwthSTR;
            attr.INT = define.GrpwthINT;
            attr.DEX = define.GrpwthDEX;
        }

        /// <summary>
        /// 加载装备属性
        /// </summary>
        /// <param name="attr"></param>
        /// <param name="equips"></param>
        private void LoadEquipAttributes(AttributeData attr, List<EquipDefine> equips)
        {
            attr.Reset();
            if (equips == null) return;
            foreach (var define in equips)
            {
                attr.MaxHP += define.MaxHP;
                attr.MaxMP += define.MaxMP;
                attr.STR += define.STR;
                attr.INT += define.INT;
                attr.DEX += define.DEX;
                attr.AD += define.AD;
                attr.AP += define.AP;
                attr.AWI += define.AWI;
                attr.AWO += define.AWO;
                attr.AF += define.AF;
                attr.AS += define.AS;
                attr.DEF += define.DEF;
                attr.MDEF += define.MDEF;
                attr.WIDEF += define.WIDEF;
                attr.WODEF += define.WODEF;
                attr.FDEF += define.FDEF;
                attr.SDEF += define.SDEF;
                attr.SPD += define.SPD;
                attr.CRI += define.CRI;
            }
        }
    }
}
