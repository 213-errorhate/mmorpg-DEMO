using Services;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIGuildApplyItem : ListView.ListViewItem {

	public Text nickname;
	public Text @class;
	public Text level;

	public NGuildApplyInfo Info;

	public void SetItemInfo(NGuildApplyInfo item)
	{
		Info = item;
		if (nickname != null) nickname.text = Info.Name;
		if (@class != null) @class.text = Info.Class.ToString();
		if(level != null) level.text = Info.Level.ToString();
	}

	public void OnAccept()
	{
		MessageBox.Show(string.Format("要通过[{0}]的公会申请吗?", Info.Name), "审批申请", MessageBoxType.Confirm, "同意加入", "取消").OnYes = () =>
		{
			GuildService.Instance.SendGuildJoinApply(true, Info);
		};
	}
	
	public void OnDecline()
	{
        MessageBox.Show(string.Format("要拒绝[{0}]的公会申请吗?", Info.Name), "审批申请", MessageBoxType.Confirm, "同意加入", "取消").OnYes = () =>
        {
            GuildService.Instance.SendGuildJoinApply(false, Info);
        };
    }
}
