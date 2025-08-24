using Common.Data;
using Managers;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestSystem : UIWindow {
	public Text title;

	public GameObject itemPrefab;

	public TabView Tabs;
	public ListView listMain;
	public ListView listBranch;

	public UIQuestInfo questInfo;

	private bool showAvailableList = false;
	
	void Start () {
		listMain.onItemSelected += OnQuestSelected;
		listBranch.onItemSelected += OnQuestSelected;
		Tabs.OnTabSelect += OnSelectTab;
		RefreshUI();
		
	}

    private void OnSelectTab(int idx)
    {
		showAvailableList = idx == 1;
		RefreshUI();
    }

	private void OnDestroy() 
	{

	}

    private void RefreshUI()
    {
		ClearAllQuestList();
		InitAllQuestItems();
    }

	/// <summary>
	/// 初始化所以装备列表
	/// </summary>
	/// <returns></returns>
    private void InitAllQuestItems()
    {
		foreach (var kv in QuestManager.Instance.allQuests) 
		{
			if (showAvailableList)
			{
				if (kv.Value.Info != null)
					continue;
			}
			else 
			{
				if (kv.Value.Info == null)
					continue;
			}


			GameObject go = Instantiate(itemPrefab, kv.Value.Define.Type == QuestType.Main ? listMain.transform : listBranch.transform);
			UIQuestItem ui = go.GetComponent<UIQuestItem>();
			ui.SetQuestInfo(kv.Value);
			if (kv.Value.Define.Type == QuestType.Main)
				listMain.AddItem(ui);
			else
				listBranch.AddItem(ui);
		}
    }

    private void ClearAllQuestList()
    {
		listMain.RemoveAll();
		listBranch.RemoveAll();
    }

    private void OnQuestSelected(ListView.ListViewItem item)
	{
		UIQuestItem questItem = item as UIQuestItem;
		questInfo.SetQuestInfo(questItem.quest);
		if (item.owner == listMain) 
		{
			listBranch.UnCheck();
		}
		else if (item.owner == listBranch)
        {
			listMain.UnCheck();
        }
	}
}
