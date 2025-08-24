using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Battle
{
    public class AttributeData
    {
        public float[] Data = new float[(int)AttributeType.MAX];

        /// <summary>
        /// 最大生命
        /// </summary>
        public float MaxHP { get { return Data[(int)AttributeType.MaxHP]; } set { Data[(int)AttributeType.MaxHP] = value; } }
        /// <summary>
        /// 最大法力
        /// </summary>
        public float MaxMP { get { return Data[(int)AttributeType.MaxMP]; } set { Data[(int)AttributeType.MaxMP] = value; } }
        /// <summary>
        /// 力量
        /// </summary>
        public float STR { get { return Data[(int)AttributeType.STR]; } set { Data[(int)AttributeType.STR] = value; } }
        /// <summary>
        /// 智力
        /// </summary>
        public float INT { get { return Data[(int)AttributeType.INT]; } set { Data[(int)AttributeType.INT] = value; } }
        /// <summary>
        /// 敏捷
        /// </summary>
        public float DEX { get { return Data[(int)AttributeType.DEX]; } set { Data[(int)AttributeType.DEX] = value; } }
        /// <summary>
        /// 物理攻击
        /// </summary>
        public float AD { get { return Data[(int)AttributeType.AD]; } set { Data[(int)AttributeType.AD] = value; } }
        /// <summary>
        /// 法术攻击
        /// </summary>
        public float AP { get { return Data[(int)AttributeType.AP]; } set { Data[(int)AttributeType.AP] = value; } }
        /// <summary>
        /// 风属性攻击
        /// </summary>
        public float AWI { get { return Data[(int)AttributeType.AWI]; } set { Data[(int)AttributeType.AWI] = value; } }
        /// <summary>
        /// 林属性攻击
        /// </summary>
        public float AWO { get { return Data[(int)AttributeType.AWO]; } set { Data[(int)AttributeType.AWO] = value; } }
        /// <summary>
        /// 火属性攻击
        /// </summary>
        public float AF { get { return Data[(int)AttributeType.AF]; } set { Data[(int)AttributeType.AF] = value; } }
        /// <summary>
        /// 山属性攻击
        /// </summary>
        public float AS { get { return Data[(int)AttributeType.AS]; } set { Data[(int)AttributeType.AS] = value; } }
        /// <summary>
        /// 物理防御
        /// </summary>
        public float DEF { get { return Data[(int)AttributeType.DEF]; } set { Data[(int)AttributeType.DEF] = value; } }
        /// <summary>
        /// 法术防御
        /// </summary>
        public float MDEF { get { return Data[(int)AttributeType.MDEF]; } set { Data[(int)AttributeType.MDEF] = value; } }
        /// <summary>
        /// 风属性防御力
        /// </summary>
        public float WIDEF { get { return Data[(int)AttributeType.WIDEF]; } set { Data[(int)AttributeType.WIDEF] = value; } }
        /// <summary>
        /// 林属性防御力
        /// </summary>
        public float WODEF { get { return Data[(int)AttributeType.WODEF]; } set { Data[(int)AttributeType.WODEF] = value; } }
        /// <summary>
        /// 火属性防御力
        /// </summary>
        public float FDEF { get { return Data[(int)AttributeType.FDEF]; } set { Data[(int)AttributeType.FDEF] = value; } }
        /// <summary>
        /// 山属性防御力
        /// </summary>
        public float SDEF { get { return Data[(int)AttributeType.SDEF]; } set { Data[(int)AttributeType.SDEF] = value; } }
        /// <summary>
        /// 攻击速度
        /// </summary>
        public float SPD { get { return Data[(int)AttributeType.SPD]; } set { Data[(int)AttributeType.SPD] = value; } }
        /// <summary>
        /// 暴击概率
        /// </summary>
        public float CRI { get { return Data[(int)AttributeType.CRI]; } set { Data[(int)AttributeType.CRI] = value; } }


        public void Reset()
        {
            for (int i = 0; i < (int)AttributeType.MAX; i++)
            {
                Data[i] = 0;
            }
        }
    }
}
