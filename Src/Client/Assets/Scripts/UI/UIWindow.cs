using Managers;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIWindow : MonoBehaviour {
	public delegate void CloseHandler(UIWindow sender, WindowResult result);
	public event CloseHandler OnClose;

	public GameObject Root;
	public virtual Type Type { get { return GetType(); } }

	public enum WindowResult 
	{
		None = 0,
		Yes,
		No,
	}

	public void Close(WindowResult result = WindowResult.None) 
	{
		switch (result) 
		{
			case WindowResult.None:
                SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Close);
				break;
			case WindowResult.Yes:
                SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Confirm);
				break;
			case WindowResult.No:
                SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Click);
				break;
        }
		UIManager.Instance.Close(Type);
		if (OnClose != null) 
			OnClose(this, result);
		OnClose = null;
	}

	public virtual void OnCloseClick() 
	{
		Close();
	}
	public virtual void OnYesClick() 
	{
		Close(WindowResult.Yes);
	}

	public virtual void OnNoClick()
	{
        Close(WindowResult.No);
	}

	void MouseDown() 
	{
		Debug.LogFormat(name + " Clicked");
	}
}
