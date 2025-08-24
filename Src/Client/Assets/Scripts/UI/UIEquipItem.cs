using Managers;
using Models;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIEquipItem : MonoBehaviour, IPointerClickHandler {
	public Image icon;
	public Text title;
	public Text Level;
	public Text limitClass;
	public Text limitCategory;
	public Image background;
	public Sprite normalBg;
	public Sprite selectedBg;
	private bool select = true;

	public int index { get; set; }
	private UICharEquip owner;
	private Item item;
	public bool isEquiped = false;
	public bool Selected 
	{
		get { return select; }
		set 
		{
			select = value;
			background.overrideSprite = select ? normalBg : selectedBg;
		}
	}

	public void SetEquipItem(int idx, Item item, UICharEquip owner, bool equiped)
	{
		this.owner = owner;
		index = idx;
		this.item = item;
		isEquiped = equiped;
		if (title != null) title.text = item.itemDefine.Name;
		if (Level != null) Level.text = item.itemDefine.Level.ToString();
		if (limitClass != null) limitClass.text = item.itemDefine.LimitClass.ToString();
		if (limitCategory != null) limitCategory.text = item.itemDefine.Category;
		if (icon != null) icon.overrideSprite = Resloader.Load<Sprite>(item.itemDefine.Icon);
	}

	public void OnPointerClick(PointerEventData eventData)
    {
		if (isEquiped)
		{
			UnEquip();
		}
		else 
		{
			if (!select)
			{
				Selected = true;
				DoEquip();
			}
			else
			{
				owner.CancelSelect(this);
				Selected = false;
			}
		}
    }

    private void DoEquip()
    {
		var msg = MessageBox.Show(string.Format("要装备{0}吗?", item.itemDefine.Name), "确认", MessageBoxType.Confirm);
		msg.OnYes = () =>
		{
			var oldEquip = EquipManager.Instance.GetEquip(item.equipDefine.Slot);
			if (oldEquip != null)
			{
				var newEquip = MessageBox.Show("你确定要替换掉{0}吗?", "确定", MessageBoxType.Confirm);
				newEquip.OnYes = () =>
				{
					owner.DoEnquip(item);
				};
			}
			else owner.DoEnquip(item);
		};
    }

	private void UnEquip()
	{
		var msg = MessageBox.Show(string.Format("你确定要换下{0}吗?", item.itemDefine.Name), "确认", MessageBoxType.Confirm);
		msg.OnYes = () =>
		{
			owner.UnEnquip(item);
		};
	}
}
