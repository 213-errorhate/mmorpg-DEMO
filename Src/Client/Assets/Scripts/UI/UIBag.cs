using Common.Data;
using Managers;
using Models;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIBag : UIWindow {

	public Text money;
	public Transform[] pages;
	public GameObject bagItem;

	private List<Image> slots;
	void Start () {
		if (slots == null) 
		{
			slots = new List<Image>();
			for (int page = 0; page < pages.Length; page++)
				slots.AddRange(pages[page].GetComponentsInChildren<Image>(true));
		}
		StartCoroutine(InitBags());
	}

    IEnumerator InitBags()
    {
		for (int i = 0; i < BagManager.Instance.Items.Length; i++) 
		{
			var item = BagManager.Instance.Items[i];
			if (item.ItemId > 0) 
			{
				GameObject go = Instantiate(bagItem, slots[i].transform);
				UIIconItem ui = go.GetComponent<UIIconItem>();
				ItemDefine def = ItemManager.Instance.Items[item.ItemId].itemDefine;
				ui.SetMainIcon(def.Icon, item.Count.ToString());
			}
		}
		for (int i = BagManager.Instance.Items.Length; i < slots.Count; i++)
			slots[i].color = Color.gray;
		SetMoney();
		yield return null;
    }

	public void SetMoney() 
	{
		money.text = User.Instance.CurrentCharacterInfo.Gold.ToString();
	}

	private void Clear() 
	{
		for (int i = 0; i < slots.Count; i++) 
		{
			if (slots[i].transform.childCount > 0)
				Destroy(slots[i].transform.GetChild(0));
		}
	}

	public void OnReset() 
	{
		BagManager.Instance.Reset();
		Clear();
		StartCoroutine(InitBags());
	}
}
