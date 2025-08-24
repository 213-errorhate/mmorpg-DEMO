using Common.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIShopItem : MonoBehaviour {
    public Image icon;
    public Text title;
    public Text price;
    public Text count;
    public Text career;

    public Image background;
    public Sprite normalBg;
    public Sprite selectBg;

    public int ShopItemID { get; set; }
    private UIShop shop;
    public ItemDefine item;
    private ShopItemDefine ShopItem { get; set; }

    private bool selected;
    public bool Selected 
    {
        get { return selected; }
        set 
        {
            selected = value;
            background.overrideSprite = selected ? selectBg : normalBg;
        }
    }

	void Start () {
		
	}

    public void SetShopItem(int id, ShopItemDefine shopItem, UIShop owner)
    {
        shop = owner;
        ShopItemID = id;
        ShopItem = shopItem;
        item = DataManager.Instance.Items[ShopItem.ItemID];
        title.text = item.Name;
        career.text = DataManager.Instance.Items[shopItem.ItemID].LimitClass.ToString();
        price.text = ShopItem.Price.ToString();
        count.text = "x" + shopItem.Count.ToString();
        icon.overrideSprite = Resloader.Load<Sprite>(item.Icon);
    }

    public void OnSelect(BaseEventData eventData) 
    {
        Selected = true;
        shop.SelectShopItem(this);
    }
}
