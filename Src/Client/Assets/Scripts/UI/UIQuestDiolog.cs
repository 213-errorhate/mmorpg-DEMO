using Models;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIQuestDiolog : UIWindow {
	public UIQuestInfo questInfo;

	public Quest quest;
	public GameObject openButon;
	public GameObject submitButton;
	void Start () {
		
	}
	
	public void SetQuest(Quest quest)
	{
		this.quest = quest;
		UpdateQuest();
		if (quest.Info == null) 
		{
			openButon.SetActive(true);
			submitButton.SetActive(false);
		}
		else
		{
			if (quest.Info.Status == QuestStatus.Complated)
			{
				openButon.SetActive(false);
				submitButton.SetActive(true);
			}
			else 
			{
				openButon.SetActive(false);
				submitButton.SetActive(true);
			}
		}
	}

	public void UpdateQuest() 
	{
		if (quest != null) 
		{
			if (questInfo != null)
				questInfo.SetQuestInfo(quest);
		}
	}
}
