using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Services;
using Managers;

public class UIRegister : MonoBehaviour {
    public UILogin login;

    public InputField username;
    public InputField password;
    public InputField passwordConfirm;
    public Button buttonRegister;


    // Use this for initialization
    void Start () {
        UserService.Instance.OnRegister = OnRegister;

        buttonRegister.onClick.AddListener(OnClickRegister);
    }
	
    void OnRegister(SkillBridge.Message.Result result, string msg)
    {
        
        if (result == SkillBridge.Message.Result.Success)
        {
            MessageBox.Show(msg, "信息",MessageBoxType.Confirm);
            gameObject.SetActive(false);
            login.OnShowPanel();
        }
        else
        {
            MessageBox.Show(msg, "错误", MessageBoxType.Error);
        }
    }

    public void OnClickRegister()
    {
        if (string.IsNullOrEmpty(username.text))
        {
            MessageBox.Show("请输入账号");
            return;
        }
        if (string.IsNullOrEmpty(password.text))
        {
            MessageBox.Show("请输入密码");
            return;
        }
        if (string.IsNullOrEmpty(passwordConfirm.text))
        {
            MessageBox.Show("请输入确认密码");
            return;
        }
        if (this.password.text != passwordConfirm.text)
        {
            MessageBox.Show("两次输入的密码不一致");
            return;
        }
        UserService.Instance.SendRegister(username.text, password.text);
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Confirm);
    }

    public void InitInputField()
    {
        username.text = "";
        password.text = "";
        passwordConfirm.text = "";
    }

    public void OnShowPanel()
    {
        InitInputField();
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        gameObject.SetActive(true);
    }
}
