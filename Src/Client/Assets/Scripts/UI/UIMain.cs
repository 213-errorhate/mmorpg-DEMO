using Entities;
using Managers;
using Models;
using Services;
using SkillBridge.Message;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class UIMain : MonoSingleton<UIMain> {

    public UITeam TeamWindow;

    public UICreatureInfo targetUI;

    public UISkillSlots skillSlots;

    public UIAvatar avatar;

    protected override void OnStart () {
        targetUI.gameObject.SetActive(false);
        BattleManager.Instance.OnTargetChanged += OnTargetChanged;
        User.Instance.OnCharacterInit += skillSlots.UpdateSkills;
        skillSlots.UpdateSkills();
        avatar.SetBuffIcon(User.Instance.CurrentCharacter);
	}

    public void BackToCharSelect() 
    {
        SceneManager.Instance.LoadScene("CharSelect");
        UserService.Instance.SendGameLeave();
    }

    public void OnClickBag() 
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UIBag>();
    }

    public void OnClickEquip()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UICharEquip>();
    }

    public void OnClickQuest()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UIQuestSystem>();
    }

    public void OnClickFriend()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UIFriends>();
    }

    public void OnClickGuild()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        GuildManager.Instance.ShowGuild();
    }

    public void OnClickRide()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UIRide>();
    }

    public void OnClickSetting()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UISetting>();
    }

    public void OnClickSkill()
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        UIManager.Instance.Show<UISkill>();
    }

    public void ShowTeamUI(bool show)
    {
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        TeamWindow.ShowTeam(show);
    }

    private void OnTargetChanged(Creature target)
    {
        if (target != null)
        {
            if (!targetUI.isActiveAndEnabled) targetUI.gameObject.SetActive(true);
            targetUI.Target= target;
        }
        else
        {
            targetUI.gameObject.SetActive(false);
        }
    }
}
