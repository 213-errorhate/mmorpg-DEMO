using Services;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGuildList : UIWindow {

	public GameObject itemPrefab;
	public ListView listMain;
	public Transform itemRoot;
	public UIGuildInfo uiInfo;
	public UIGuildItem selectItem;
	void Start () {
		listMain.onItemSelected += OnGuildMemberSelected;
		uiInfo.Info = null;
		GuildService.Instance.OnGuildListResult += UpdateGuildList;
		GuildService.Instance.SendGuildListRequest();
	}

	private void OnDestroy()
    {
		GuildService.Instance.OnGuildListResult -= UpdateGuildList;
    }
	
	private void UpdateGuildList(List<NGuildInfo> guilds)
    {
		ClearList();
		InitItems(guilds);
    }

	public void OnGuildMemberSelected(ListView.ListViewItem item)
    {
		selectItem = item as UIGuildItem;
		uiInfo.Info = selectItem.Info;
    }

	/// <summary>
	/// 初始化所有公会列表
	/// </summary>
	/// <returns></returns>
	private void InitItems(List<NGuildInfo> guilds)
	{
		foreach (var item in guilds)
		{
			GameObject go = Instantiate(itemPrefab, listMain.transform);
			go.SetActive(true);
			UIGuildItem ui = go.GetComponent<UIGuildItem>();
			ui.SetGuildInfo(item);
			listMain.AddItem(ui);
		}
	}

	private void ClearList()
	{
		listMain.RemoveAll();
	}

	public void OnClickJoin()
    {
		if (selectItem == null)
        {
			MessageBox.Show("请选择要加入的公会");
			return;
        }
		MessageBox.Show(string.Format("你确定要加入公会[{0}]吗?", selectItem.Info.GuildName), "申请加入公会", MessageBoxType.Confirm, "申请", "取消").OnYes = () => {
			GuildService.Instance.SendGuildJoinRequest(selectItem.Info.Id);
		};

    }
}
