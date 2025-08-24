using Managers;
using Models;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRide : UIWindow{

    public Text descript;
    public GameObject itemPrefab;
    public ListView listMain;
    public UIRideItem selectedItem;

    void Start()
    {
        RefreshUI();
        listMain.onItemSelected += OnItemSelected;
    }
    private void RefreshUI()
    {
        ClearRideItems();
        InitRideItems();
    }

    public void OnItemSelected(ListView.ListViewItem item)
    {
        selectedItem = item as UIRideItem;
        descript.text = selectedItem.item.itemDefine.Description;
    }


    /// <summary>
    /// 初始化已经坐骑的列表
    /// </summary>
    public void InitRideItems()
    {
        foreach (var kv in ItemManager.Instance.Items)
        {
            if (kv.Value.itemDefine.Type == ItemType.Ride)
            {
                GameObject go = Instantiate(itemPrefab, listMain.transform);
                go.SetActive(true);
                UIRideItem ui = go.GetComponent<UIRideItem>();
                ui.SetRideItem(kv.Value, this, false);
                listMain.AddItem(ui);
            }
        }
    }

    public void ClearRideItems()
    {
        listMain.RemoveAll();
    }

    public void OnRide()
    {
        if (selectedItem == null)
        {
            MessageBox.Show("请选择要召唤的坐骑", "提示");
            return;
        }
        User.Instance.Ride(selectedItem.item.Id);
        InputManager.Instance.IsRide = true;
        OnCloseClick();
    }

    public void OnRideCancel()
    {
        if (User.Instance.CurrentRide != 0)
        {
            MessageBox.Show("你还没有召唤坐骑！", "提示");
            return;
        }
        User.Instance.Ride(0);
        InputManager.Instance.IsRide = false;
        OnCloseClick();
    }
}
