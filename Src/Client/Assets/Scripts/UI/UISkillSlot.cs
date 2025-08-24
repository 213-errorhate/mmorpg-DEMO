using Battle;
using Managers;
using Models;
using SkillBridge.Message;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UISkillSlot : MonoBehaviour, IPointerClickHandler {

	public Image icon;
	public Image overlay;
	public Text cdText;
	private Skill skill;

	void Start () {
		overlay.enabled = false;
		cdText.enabled = false;
	}
	
	void Update () {
		if(skill == null) return;
		if (skill.CD > 0)
		{
			if (!overlay.enabled) overlay.enabled = true;
			if(!cdText.enabled) cdText.enabled = true;
			overlay.fillAmount = skill.CD / skill.Define.CD;
			cdText.text = ((int)Math.Ceiling(skill.CD)).ToString();
		}
		else
		{
			if(overlay.enabled)overlay.enabled = false;
			if(cdText.enabled) cdText.enabled = false;
		}
	}

	private void OnPositionSelected(Vector3 pos)
	{
		BattleManager.Instance.CurrentPosition = GameObjectTool.WorldToLogicN(pos);
		CastSkill();
	}

	public void OnPointerClick(PointerEventData eventData) 
	{
		if (skill.Define.CastTarget == Common.Battle.TargetType.Position)
		{
			TargetSelector.ShowSelector(User.Instance.CurrentCharacter.position, skill.Define.CastRange, skill.Define.AOERange, OnPositionSelected);
			return;
		}
		CastSkill();
	}


    public void CastSkill()
	{
		SkillResult result = skill.CanCast(BattleManager.Instance.CurrentTarget);
		switch (result)
		{
			case SkillResult.InvalidTarget:
                MessageBox.Show("技能：" + skill.Define.Name + "未选定目标");
				return;
			case SkillResult.OutOfMp:
                MessageBox.Show("技能：" + skill.Define.Name + "所需MP不足");
                return;
			case SkillResult.CoolDown:
                MessageBox.Show("技能：" + skill.Define.Name + "还在冷却中");
                return;
            case SkillResult.OutOfRange:
                MessageBox.Show("技能：" + skill.Define.Name + "释放距离过远");
                return;
        }
		BattleManager.Instance.CastSkill(skill);
    }

	internal void SetSkill(Skill value)
	{
		skill = value;
		if (icon != null)
		{
            icon.overrideSprite = Resloader.Load<Sprite>(skill.Define.Icon);
			icon.SetAllDirty();
        }
	}
}
