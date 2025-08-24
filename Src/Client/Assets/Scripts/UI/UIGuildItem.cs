using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGuildItem : ListView.ListViewItem {

	public Text id;
	public Text name;
	public Text count;
	public Text leader;
	public Image background;
	public Sprite normalBg;
	public Sprite selectedBg;

	public NGuildInfo Info;

	public void OnSelect(bool selected)
    {
		background.overrideSprite = selected ? selectedBg : normalBg;
    }

	public void SetGuildInfo(NGuildInfo item)
	{
		Info = item;
		if (id != null) id.text = Info.Id.ToString();
		if (name != null) name.text = Info.GuildName;
		if (count != null) count.text = Info.memberCount.ToString();
		if (leader != null) leader.text = Info.leaderName;
	}
}
