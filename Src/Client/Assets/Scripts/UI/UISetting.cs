using Managers;
using Models;
using Services;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISetting : UIWindow {

	public void ExitToCharSelect()
	{
        SceneManager.Instance.LoadScene("CharSelect");
		SoundManager.Instance.PlayMusic(SoundDefine.Music_Select, true);
		UserService.Instance.SendGameLeave();
	}

	public void SystemConfig()
	{
		UIManager.Instance.Show<UISystemConfig>();
	}

	public void ExitGame()
	{
		UserService.Instance.SendGameLeave(true);
	}
}
