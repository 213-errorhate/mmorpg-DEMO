using Managers;
using Models;
using Services;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIFriends : UIWindow {

	public GameObject itemPrefab;
	public ListView listMain;
	public Transform itemRoot;
	public UIFriendItem selectedItem;
	void Start () {
		FriendService.Instance.OnFriendUpdate = RefreshUI;
		listMain.onItemSelected += OnFriendSelected;
		RefreshUI();
	}
	
	public void OnFriendSelected(ListView.ListViewItem item)
    {
		selectedItem = item as UIFriendItem;
    }

	public void OnClickFriendAdd()
    {
		InputBox.Show("输入要添加的好友名称或ID", "添加好友").OnSubmit += OnFriendAddSubmit;
    }

    public void OnClickFriendChallenge()
    {
        if (selectedItem == null)
        {
            MessageBox.Show("请选择要挑战的好友");
            return;
        }
        if (selectedItem.Info == null)
        {
            MessageBox.Show("未存在好友");
            return;
        }
        if (selectedItem.Info.Status == 0)
        {
            MessageBox.Show("请选择在线的好友");
            return;
        }
        MessageBox.Show(string.Format("确定要挑战好友[{0}]吗?", selectedItem.Info.friendInfo.Name), "挑战好友", MessageBoxType.Confirm, "邀请", "取消").OnYes = () => {
            ArenaService.Instance.SendArenaChallengeRequest(selectedItem.Info.friendInfo.Id, selectedItem.Info.friendInfo.Name);
        };
    }

    private bool OnFriendAddSubmit(string input, out string tips)
    {
		tips = "";
		int friendId = 0;
		string friendName = "";
		if (!int.TryParse(input, out friendId))
			friendName = input;
		if (friendId == User.Instance.CurrentCharacterInfo.Id || friendName == User.Instance.CurrentCharacterInfo.Name)
        {
			tips = "? ? ?,不能添加自己哦!";
			return false;
        }
		FriendService.Instance.SendFriendAddRequest(friendId, friendName);
		return true;
    }

	public void OnClickFriendChat()
    {
		MessageBox.Show("功能未实装");
    }

	public void OnClickFriendTeamInvite()
    {
		if (selectedItem == null)
        {
			MessageBox.Show("请选择要邀请的好友");
			return;
        }
		if (selectedItem.Info == null)
        {
			MessageBox.Show("未存在好友");
			return;
        }
		if (selectedItem.Info.Status == 0)
        {
			MessageBox.Show("请选择在线的好友");
			return;
        }
		MessageBox.Show(string.Format("确定要邀请好友[{0}]加入队伍吗?", selectedItem.Info.friendInfo.Name),"邀请好友组队",MessageBoxType.Confirm, "邀请","取消").OnYes = () => {
			TeamService.Instance.SendTeamInviteRequest(selectedItem.Info.friendInfo.Id, selectedItem.Info.friendInfo.Name);
		};
    }

	public void OnClickFriendRemove()
    {
		if (selectedItem == null)
        {
			MessageBox.Show("请先选择要删除的好友");
        }
		if (selectedItem.Info == null)
		{
			MessageBox.Show("未存在好友");
			return;
		}
		MessageBox.Show(string.Format("确定要删除好友[{0}]吗?", selectedItem.Info.friendInfo.Name), "删除好友", MessageBoxType.Confirm, "删除", "取消").OnYes = () =>
		{
			FriendService.Instance.SendFriendRemoveRequest(selectedItem.Info.Id, selectedItem.Info.friendInfo.Id);
		};
    }

	private void RefreshUI()
    {
		ClearFriendList();
		InitFriendItems();
    }

	/// <summary>
	/// 初始化所有好友列表
	/// </summary>
	/// <returns></returns>
	private void InitFriendItems()
    {
		foreach (var item in FriendManager.Instance.allFriends)
        {
			GameObject go = Instantiate(itemPrefab, listMain.transform);
			UIFriendItem ui = go.GetComponent<UIFriendItem>();
			ui.SetFriendInfo(item);
			listMain.AddItem(ui); 
        }
    }
	
	private void ClearFriendList()
    {
		listMain.RemoveAll();
    }
}
