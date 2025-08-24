using Common.Data;
using Managers;
using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIShop : UIWindow {
	public Text title;
	public Text money;

	public GameObject shopItem;
	private ShopDefine shop;
	public Transform[] itemRoot;

	public Text itemName;
	public Text itemMessage;
	public Text moneyCount;

	private UIShopItem selectedItem;
	void Start () {
		StartCoroutine(InitItems());
	}

	IEnumerator InitItems() 
	{
		int count = 0;
		int page = 0;
		foreach (var kv in DataManager.Instance.ShopItems[shop.ID]) 
		{
			if (kv.Value.Status > 0 && page<itemRoot.Length) 
			{
				GameObject go = Instantiate(shopItem, itemRoot[page]);
				go.SetActive(true);
				UIShopItem ui = go.GetComponent<UIShopItem>();
				ui.SetShopItem(kv.Key, kv.Value, this);
				count++;
				if (count >= 18) 
				{
					count = 0;
					page++;
					itemRoot[page].gameObject.SetActive(true);
				}
			}
			yield return null;
		}
	}

	public void SetShop(ShopDefine shop) 
	{
		this.shop = shop;
		title.text = shop.Name;
		money.text = User.Instance.CurrentCharacterInfo.Gold.ToString();
	}

	public void SelectShopItem(UIShopItem item)
	{
		if (selectedItem != null)
			selectedItem.Selected = false;
		itemName.text = item.title.text;
		itemMessage.text = item.item.Description;
		moneyCount.text = item.price.text;
		selectedItem = item;
	}

	public void OnClickBug() 
	{
		if (selectedItem == null) 
		{
			MessageBox.Show("请选择要购买的道具", "购买提示");
		}
		if (!ShopManager.Instance.BuyItem(shop.ID, selectedItem.ShopItemID)) 
		{

		}
	}
}
