using Managers;
using Models;
using Services;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGuild : UIWindow {

	public GameObject itemPrefab;
	public ListView listMain;
	public Transform itemRoot;
	public UIGuildInfo uiInfo;
	public UIGuildMemberItem selectedItem;

	public GameObject panelAdmin;
	public GameObject panelLeader;

	void Start () {
		GuildService.Instance.OnGuildUpdate += UpdateUI;
		listMain.onItemSelected += OnGuildMemberSelected;
		UpdateUI();
	}

	private void OnDestroy()
    {
		GuildService.Instance.OnGuildUpdate -= null;
	}

	private void UpdateUI()
    {
		uiInfo.Info = GuildManager.Instance.guildInfo;

		ClearList();
		InitItems();

		panelAdmin.SetActive(GuildManager.Instance.myMemberInfo.Title > GuildTitle.None);
		panelLeader.SetActive(GuildManager.Instance.myMemberInfo.Title == GuildTitle.President);
    }

	private void OnGuildMemberSelected(ListView.ListViewItem item)
    {
		selectedItem = item as UIGuildMemberItem;
    }

	/// <summary>
	/// 初始化所有公会成员
	/// </summary>
	/// <returns></returns>
	private void InitItems()
	{
		foreach (var item in GuildManager.Instance.guildInfo.Members)
		{
			GameObject go = Instantiate(itemPrefab, listMain.transform);
			go.SetActive(true);
			UIGuildMemberItem ui = go.GetComponent<UIGuildMemberItem>();
			ui.SetGuildMemberInfo(item);
			listMain.AddItem(ui);
		}
	}

	private void ClearList()
	{
		listMain.RemoveAll();
	}

	public void OnClickAppliesList()
    {
		UIManager.Instance.Show<UIGuildApplyList>();
    }

	public void OnClickLeave()
    {
		MessageBox.Show("你确定要离开公会吗? !.!", "离开公会", MessageBoxType.Confirm, "离开", "取消").OnYes = () =>
		{
			GuildService.Instance.SendGuildLeaveRequest();
		};
    }

	public void OnClickChat()
    {
		
    }

	public void OnClickKickout()
    {
        if (selectedItem == null)
        {
            MessageBox.Show("请选择要踢出的成员");
            return;
        }
        MessageBox.Show(string.Format("要将[{0}]踢出公会吗?", selectedItem.Info.Info.Name), "踢出公会", MessageBoxType.Confirm, "踢出", "取消").OnYes = () =>
        {
            GuildService.Instance.SendAdminCommand(GuildAdminCommand.Kickout, selectedItem.Info.Info.Id);
        };
    }

	public void OnClickPromote()
    {
        if (selectedItem == null)
        {
            MessageBox.Show("请选择要晋升的成员");
            return;
        }
        if (selectedItem.Info.Title != GuildTitle.None)
        {
            MessageBox.Show("无法晋升管理员");
            return;
        }
        MessageBox.Show(string.Format("要晋升[{0}]为副会长吗?", selectedItem.Info.Info.Name), "晋升", MessageBoxType.Confirm, "确认", "取消").OnYes = () =>
        {
            GuildService.Instance.SendAdminCommand(GuildAdminCommand.Promote, selectedItem.Info.Info.Id);
        };
    }

	public void OnClickDepose()
    {
		if (selectedItem == null)
		{
			MessageBox.Show("请选择要罢免的成员");
			return;
		}
		if (selectedItem.Info.Title == GuildTitle.None)
		{
			MessageBox.Show("对方已经是最低权限的成员类型了！");
			return;
		}
        MessageBox.Show(string.Format("要罢免[{0}]的职务为普通成员吗?", selectedItem.Info.Info.Name), "罢免职务", MessageBoxType.Confirm, "确认", "取消").OnYes = () =>
        {
            GuildService.Instance.SendAdminCommand(GuildAdminCommand.Depost, selectedItem.Info.Info.Id);
        };
    }

	public void OnClickTransfer()
    {
        if (selectedItem == null)
        {
            MessageBox.Show("请选择要转让的成员");
            return;
        }
        MessageBox.Show(string.Format("要转让权限给[{0}]成员吗?", selectedItem.Info.Info.Name), "转让权限", MessageBoxType.Confirm, "确认", "取消").OnYes = () =>
        {
            GuildService.Instance.SendAdminCommand(GuildAdminCommand.Transfer, selectedItem.Info.Info.Id);
        };
    }

	public void OnClickSetNotice()
    {//修改公会宗旨
		InputBox.Show("修改公会宣言", "请输入修改的公会宣言", "提交", "取消").OnSubmit += OnGuildNoticeSubmit;
    }

	private bool OnGuildNoticeSubmit(string inputText,out string tips)
	{
		tips = "";
		if (inputText == null) inputText = "";
		if (inputText != "")
		{
            GuildService.Instance.SendAdminCommand(GuildAdminCommand.Notice, User.Instance.CurrentCharacterInfo.Id, inputText);
			return true
;        }

        tips = "输入公会宣言格式不正确或为空\n公会宣言为3-50个字符\n";
		return false;

    }
}
