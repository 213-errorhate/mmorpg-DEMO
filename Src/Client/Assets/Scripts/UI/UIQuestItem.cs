using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestItem : ListView.ListViewItem {
	public Text title;

	public Image backgorund;
	public Sprite normalBg;
	public Sprite selectedBg;

	public Quest quest;

	private bool isEquiped = false;
	
	public override void onSelected(bool selected) 
	{
		backgorund.overrideSprite = selected ? selectedBg : normalBg;
	}

	void Start () {
		
	}

	public void SetQuestInfo(Quest item)
	{
		quest = item;
		if (title != null) title.text = quest.Define.Name;
	}
}
