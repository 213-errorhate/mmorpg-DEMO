using Managers;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : Singleton<UIManager> {
	class UIElement 
	{
		public string Resources;
		public bool Cache;
		public GameObject Instance;
	}

	private Dictionary<Type, UIElement> UIResources = new Dictionary<Type, UIElement>();

	public UIManager() 
	{
        UIResources.Add(typeof(UISetting), new UIElement { Resources = "UI/UISetting", Cache = true });
        UIResources.Add(typeof(UISystemConfig), new UIElement { Resources = "UI/UISystemConfig", Cache = true });
        UIResources.Add(typeof(UIBag), new UIElement() { Resources = "UI/UIBag", Cache = false });
		UIResources.Add(typeof(UIShop), new UIElement() { Resources = "UI/UIShop", Cache = false });
		UIResources.Add(typeof(UICharEquip), new UIElement() { Resources = "UI/UICharEquip", Cache = false });
		UIResources.Add(typeof(UIQuestSystem), new UIElement { Resources = "UI/UIQuestSystem", Cache = false });
		UIResources.Add(typeof(UIQuestDiolog), new UIElement { Resources = "UI/UIQuestDialog", Cache = false });
		UIResources.Add(typeof(UIFriends), new UIElement { Resources = "UI/UIFriends", Cache = false });
		UIResources.Add(typeof(UIGuildPopNoGuild), new UIElement { Resources = "UI/UIGuildPopNoGuild", Cache = false });
		UIResources.Add(typeof(UIGuildPopCreate), new UIElement { Resources = "UI/UIGuildPopCreate", Cache = false });
		UIResources.Add(typeof(UIGuildList), new UIElement { Resources = "UI/UIGuildList", Cache = false });
		UIResources.Add(typeof(UIGuild), new UIElement { Resources = "UI/UIGuild", Cache = false });
        UIResources.Add(typeof(UIGuildApplyList), new UIElement { Resources = "UI/UIGuildApplyList", Cache = false });
        UIResources.Add(typeof(UIPopChatMenu), new UIElement { Resources = "UI/UIPopChatMenu", Cache = true });
        UIResources.Add(typeof(UIRide), new UIElement { Resources = "UI/UIRide", Cache = false });
		UIResources.Add(typeof(UISkill), new UIElement { Resources = "UI/UISkill", Cache = false });
    }

	///<summary>
	///Show UI
	///</summary>
	public T Show<T>() 
	{
		SoundManager.Instance.PlaySound("ui_open");
		Type type = typeof(T);
		if (UIResources.ContainsKey(type))
		{
			UIElement info = UIResources[type];
			if (info.Instance != null)
			{
				info.Instance.SetActive(true);
			}
			else
			{
				UnityEngine.Object prefab = Resources.Load(info.Resources);
				if (prefab == null)
				{
					return default(T);
				}
				info.Instance = (GameObject)GameObject.Instantiate(prefab);
			}
			return info.Instance.GetComponent<T>();
		}
		return default(T);
	}

	public void Close(Type type) 
	{
		SoundManager.Instance.PlaySound("ui_close");
		if (UIResources.ContainsKey(type)) 
		{
			UIElement info = UIResources[type];
			if (info.Cache)
			{
				info.Instance.SetActive(false);
			}
			else 
			{
				GameObject.Destroy(info.Instance);
				info.Instance = null;
			}
		}
	}

	public void Close<T>()
	{
		Close(typeof(T));
	}
}
