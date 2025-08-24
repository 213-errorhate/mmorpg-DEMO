using Common.Data;
using Managers;
using Models;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestInfo : MonoBehaviour {
	public Text title;
	public Text[] targets;
	public Text description;
	public Transform[] rewardItems;
	public Text rewardMoney;
	public Text rewardExp;

	public Button navButton;
	private int npc = 0;
	void Start () {
		
	}

	public void SetQuestInfo(Quest quest) 
	{
		title.text = string.Format("[{0}]{1}", quest.Define.Type, quest.Define.Name);
		if (quest.Info == null)
		{
			description.text = quest.Define.Dialog;
			npc = quest.Define.AcceptNPC;
		}
		else 
		{
			if (quest.Info.Status == QuestStatus.Complated)
			{
				description.text = quest.Define.DialogFinish;
				npc = quest.Define.SubmitNPC;
			}
			else if (quest.Info.Status == QuestStatus.Finshed)
			{
				description.text = "任务已完成";
			}
		}
		navButton.gameObject.SetActive(npc > 0);

		if (quest.Define.Target1 != QuestTarget.None && quest.Define.Target1 == QuestTarget.Kill)
			targets[0].text = string.Format("杀死怪物{0}{1}只", DataManager.Instance.Characters[quest.Define.Target1ID].Name, quest.Define.Target1Num);
		else if (quest.Define.Target1 != QuestTarget.None && quest.Define.Target1 == QuestTarget.Item)
			targets[0].text = string.Format("提交物品{0}{1}个", DataManager.Instance.Items[quest.Define.Target1ID].Name, quest.Define.Target1Num);
		if (quest.Define.Target2 != QuestTarget.None && quest.Define.Target1 == QuestTarget.Kill)
			targets[1].text = string.Format("杀死怪物{0}{1}只", DataManager.Instance.Characters[quest.Define.Target2ID].Name, quest.Define.Target2Num);
		else if (quest.Define.Target2 != QuestTarget.None && quest.Define.Target1 == QuestTarget.Item)
			targets[1].text = string.Format("提交物品{0}{1}个", DataManager.Instance.Items[quest.Define.Target2ID].Name, quest.Define.Target2Num);
		if (quest.Define.Target3 != QuestTarget.None && quest.Define.Target1 == QuestTarget.Kill)
			targets[2].text = string.Format("杀死怪物{0}{1}只", DataManager.Instance.Characters[quest.Define.Target3ID].Name, quest.Define.Target3Num);
		else if (quest.Define.Target3 != QuestTarget.None && quest.Define.Target1 == QuestTarget.Item)
			targets[2].text = string.Format("提交物品{0}{1}个", DataManager.Instance.Items[quest.Define.Target3ID].Name, quest.Define.Target3Num);
		else if (quest.Define.Target1 == QuestTarget.None)
		{
			targets[0].text = "无";
			targets[1].text = "";
			targets[2].text = "";
		}
		else if (quest.Define.Target2 == QuestTarget.None)
		{
			targets[1].text = "";
		}
		else if (quest.Define.Target3 == QuestTarget.None) 
		{
			targets[2].text = "";
		}

		if (quest.Define.RewardItem1 != 0)
        {
            ItemShow(0, quest.Define.RewardItem1, quest.Define.RewardItem1Count);
        }
        else
		{
			if(rewardItems[0].childCount > 0)
				Destroy(rewardItems[0].GetChild(0).gameObject);
		}
		if (quest.Define.RewardItem2 != 0)
		{
            ItemShow(1, quest.Define.RewardItem2, quest.Define.RewardItem2Count);
        }
		else
		{
			if (rewardItems[1].childCount > 0)
				Destroy(rewardItems[1].GetChild(0).gameObject);
		}
		if (quest.Define.RewardItem3 != 0)
		{
            ItemShow(2, quest.Define.RewardItem3, quest.Define.RewardItem3Count);
        }
		else
		{
			if (rewardItems[2].childCount > 0)
				Destroy(rewardItems[2].GetChild(0).gameObject);
		}

		rewardMoney.text = quest.Define.RewardGold.ToString();
		rewardExp.text = quest.Define.RewardExp.ToString();

		foreach (var fitter in GetComponentsInChildren<ContentSizeFitter>())
			fitter.SetLayoutVertical();
	}

    private void ItemShow(int idx,int RewardItem, int RewardItemCount)
    {
        GameObject go;
        if (rewardItems[idx].childCount > 0)
            go = rewardItems[idx].GetChild(0).gameObject;
        else
            go = (GameObject)Instantiate(Resources.Load("UI/UIIconItem"), rewardItems[idx]);
        UIIconItem icon = go.GetComponent<UIIconItem>();
        icon.SetMainIcon(DataManager.Instance.Items[RewardItem].Icon, RewardItemCount.ToString());
    }

    public void OnClickAbandom() 
	{//放弃任务

	}

	public void OnClickNav()
	{
		if (npc != 0)
		{
            Vector3 pos = NPCManager.Instance.GetNPCPosition(npc);
            int npcMapId = NPCManager.Instance.GetNPCMapId(npc);
            User.Instance.CurrentCharacterObject.StartNav(npcMapId, pos);
            UIManager.Instance.Close<UIQuestSystem>();
        }
	}
}
