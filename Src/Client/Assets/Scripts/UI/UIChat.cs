using Candlelight.UI;
using Managers;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIChat : MonoBehaviour {

	public HyperText textArea;//聊天内容显示区域

	public TabView channelTab;

	public InputField chatText;//聊天输入控件
	public GameObject target;
	public Text chatTarget;

	public Dropdown channelSelect;
	void Start () {
		channelTab.OnTabSelect += OnDisplayChannelSelected;
		ChatManager.Instance.OnChat += RefreshUI;
	}

	private void OnDestroy()
	{
        ChatManager.Instance.OnChat -= RefreshUI;
    }

    private void Update()
	{
		InputManager.Instance.IsInputMode = chatText.isFocused;
	}

	private void OnDisplayChannelSelected(int idx)
	{
		ChatManager.Instance.displayChannel = (ChatManager.LocalChannel)idx;
		RefreshUI();
    }

	public void RefreshUI()
	{
		textArea.text = ChatManager.Instance.GetCurrentMessages();
		channelSelect.value = (int)ChatManager.Instance.sendChannel - 1;
		if (ChatManager.Instance.SendChannel == ChatChannel.Private)
		{
            target.SetActive(true);
			if (ChatManager.Instance.PrivateID != 0)
				chatTarget.text = ChatManager.Instance.PrivateName + ":";
			else
				chatTarget.text = "<无>:";
		}
		else
		{
            target.SetActive(false);
		}
	}

	public void OnClickChatLink(HyperText text, HyperText.LinkInfo link)
	{
		if (string.IsNullOrEmpty(link.Name))
			return;
		
		if (link.Name.StartsWith("c:"))
		{
			string[] strs = link.Name.Split(":".ToCharArray());
			UIPopChatMenu menu = UIManager.Instance.Show<UIPopChatMenu>();
			menu.targetId = int.Parse(strs[1]);
			menu.targetName = strs[2];
		}
	}

	public void OnClickSend()
	{
		OnEndInput(chatText.text);
	}

	public void OnEndInput(string text)
	{
		if (!string.IsNullOrEmpty(text.Trim()))
			SendChat(text);

		chatText.text = "";
	}

	private void SendChat(string content)
	{
		ChatManager.Instance.SendChat((ChatChannel)channelSelect.value, content, ChatManager.Instance.PrivateID, ChatManager.Instance.PrivateName);
	}

	public void OnSendChannelChanged(int idx)
	{
		if (ChatManager.Instance.sendChannel == (ChatManager.LocalChannel)(idx + 1))
			return;

		if (!ChatManager.Instance.SetSendChannel((ChatManager.LocalChannel)idx + 1))
			channelSelect.value = (int)ChatManager.Instance.sendChannel - 1;
		else
			RefreshUI();
	}
}
