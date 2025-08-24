using Common;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGuildInfo : MonoBehaviour {

	public Text guildName;
	public Text guildID;
	public Text leader;
	public Text notice;
	public Text memberNumber;

	private NGuildInfo info;
	public NGuildInfo Info 
	{
		get { return info; }
		set {
			info = value;
			UpdateUI();
		}
	}

	private void UpdateUI()
    {
		if (info == null)
        {
			guildName.text = "无";
			guildID.text = "ID:0";
			leader.text = "会长：无";
			notice.text = "";
			memberNumber.text = string.Format("成员数量：0/{0}", GameDefine.GuildMaxMemberCoutn);
        }
		else
        {
			guildName.text = Info.GuildName;
			guildID.text = "ID:"+Info.Id;
			leader.text = "会长："+Info.leaderName;
			notice.text = Info.Notice;
			memberNumber.text = string.Format("成员数量：{0}/{1}", Info.memberCount, GameDefine.GuildMaxMemberCoutn);
		}
	}
}
