using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Services;
using Managers;

public class UILogin : MonoBehaviour {

    public InputField username;
    public InputField password;
    public Button buttonLogin;
    public Button buttonRegister;
    public Toggle rememberMe;
    public Toggle readAgreement;

    void Start() 
    {
        UserService.Instance.OnLogin = OnLogin;

        buttonLogin.onClick.AddListener(OnClickLogin);

        int isRememberMe = PlayerPrefs.GetInt("isRememberMe");
        if (isRememberMe == 1)
        {
            rememberMe.isOn = true; 
            username.text = PlayerPrefs.GetString("UserName");
            password.text = PlayerPrefs.GetString("UserPassword");
        }
    }

    void OnLogin(SkillBridge.Message.Result result, string msg)
    {
        if (result == SkillBridge.Message.Result.Success)
        {
            if (rememberMe.isOn)
            {
                PlayerPrefs.SetString("UserName", username.text);
                PlayerPrefs.SetString("UserPassword", password.text);
            }
            PlayerPrefs.SetInt("isRememberMe", rememberMe.isOn ? 1 : 0);
            SceneManager.Instance.LoadScene("CharSelect");
            SoundManager.Instance.PlayMusic(SoundDefine.Music_Select, true);
        }
        else
        {
            MessageBox.Show(msg, "错误", MessageBoxType.Error);
        }

            
        InitInputField();
    }

    public void OnClickLogin()
    {
        if (!readAgreement.isOn)
        {
            MessageBox.Show("请勾选阅读协议");
            return;
        }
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
        UserService.Instance.SendLogin(username.text, password.text);
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Confirm);
    }

    public void InitInputField()
    {
        username.text = "";
        password.text = "";
    }

    public void OnShowPanel()
    {
        InitInputField();
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Open);
        gameObject.SetActive(true);
    }
}
