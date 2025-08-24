using Managers;
using Services;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIGuildApplyList : UIWindow {

	public GameObject itemPrefab;
	public ListView listMain;
	public Transform itemRoot;

	void Start () {
		GuildService.Instance.OnGuildUpdate += UpdateList;
		GuildService.Instance.SendGuildListRequest();
		UpdateList();
	}

    private void OnDestroy()
    {
		GuildService.Instance.OnGuildUpdate -= UpdateList;
    }

	void UpdateList()
	{
		ClearList();
		InitItems();
	}

    private void InitItems()
    {
        foreach (var item in GuildManager.Instance.guildInfo.Applys)
        {
            GameObject go = Instantiate(itemPrefab, listMain.transform);
            go.SetActive(true);
            UIGuildApplyItem ui = go.GetComponent<UIGuildApplyItem>();
            ui.SetItemInfo(item);
            listMain.AddItem(ui);
        }
    }

    private void ClearList()
    {
        listMain.RemoveAll();
    }
}
