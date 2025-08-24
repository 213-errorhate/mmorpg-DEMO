using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UISkill : UIWindow {

	public TextMeshProUGUI skillName;
    public TextMeshProUGUI descript;
	public GameObject itemPrefab;

	public ListView listMain;
	private UISkillItem selectedItem;

	void Start()
	{
		RefreshUI();
		listMain.onItemSelected += OnItemSelected;
	}

	private void OnDestroy()
	{
		
	}

	public void OnItemSelected(ListView.ListViewItem item)
	{
		selectedItem = item as UISkillItem;
		descript.text = selectedItem.item.Define.Description;
	}

	private void RefreshUI()
	{
		ClearItems();
		InitItems();
	}

	/// <summary>
	/// 初始化所有技能列表
	/// </summary>
	private void InitItems()
	{
		var Skills = User.Instance.CurrentCharacter.SkillMgr.Skills;
		foreach (var skill in Skills)
		{
			if (skill.Define.Type == Common.Battle.SkillType.Skill)
			{
                GameObject go = Instantiate(itemPrefab, listMain.transform);
                go.SetActive(true);
                UISkillItem ui = go.GetComponent<UISkillItem>();
                ui.SetItem(skill, this, false);
                listMain.AddItem(ui);
            }
		}
	}

	private void ClearItems()
	{
		listMain.RemoveAll();
	}
}
