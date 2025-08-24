using Managers;
using Services;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPopChatMenu : UIWindow, IDeselectHandler{

	public int targetId;
	public string targetName;

    public void OnDeselect(BaseEventData eventData)
    {
        var ed = eventData as PointerEventData;
        if (ed.hovered.Contains(gameObject))
            return;
        Close(WindowResult.None);
    }

    public void OnEnable()
    {
        GetComponent<Selectable>().Select();
        Root.transform.position = Input.mousePosition + new Vector3(80, 0, 0);
    }

    public void OnChat()
    {
        Close(WindowResult.No);
        ChatManager.Instance.StartPrivateChat(targetId, targetName);
    }

    public void OnAddFriend()
    {
        Close(WindowResult.No);
        FriendService.Instance.SendFriendAddRequest(targetId, targetName);
    }

    public void OnInviteTeam()
    {
        Close(WindowResult.No);
        TeamService.Instance.SendTeamInviteRequest(targetId, targetName);
    }
}
