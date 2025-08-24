using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRideItem : ListView.ListViewItem {

	public Image icon;
	public Text title;
	public Text level;

	public Image background;
	public Sprite normalBg;
	public Sprite selectedBg;

	public override void onSelected(bool selected)
	{
		background.overrideSprite = selected ? selectedBg : normalBg;
	}

	public Item item;

	public void SetRideItem(Item item,UIRide owner,bool rided)
	{
		this.item = item;
		if (title != null) title.text = item.itemDefine.Name;
		if(level != null) level.text = item.itemDefine.Level.ToString();
		if (icon != null) icon.overrideSprite = Resloader.Load<Sprite>(item.itemDefine.Icon);
	}
}
