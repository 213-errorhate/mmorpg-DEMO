using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Common.Utils;

public class UIGuildMemberItem : ListView.ListViewItem {

	public Text nickname;
	public Text @class;
	public Text level;
	public Text title;
	public Text joinTime;
	public Text status;

	public Image background;
	public Sprite normalBg;
	public Sprite selectBg;

	public NGuildMemberInfo Info;
    public override void onSelected(bool selected)
    {
		background.overrideSprite = selected ? selectBg : normalBg;
    }
    
	public void SetGuildMemberInfo(NGuildMemberInfo item)
    {
		Info = item;
		if (nickname != null) nickname.text = Info.Info.Name;
		if (@class != null) @class.text = Info.Info.Class.ToString();
		if (level != null) level.text = Info.Info.Level.ToString();
		if (title != null) title.text = Info.Title.ToString();
		if (joinTime != null) joinTime.text = TimeUtil.GetTime(Info.joinTime).ToString();
		if (status != null) status.text = Info.Status == 1 ? "在线" : TimeUtil.GetTime(Info.lastTime).ToString();
	}
}
