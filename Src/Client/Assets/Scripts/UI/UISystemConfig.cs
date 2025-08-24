using Managers;
using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISystemConfig : UIWindow {

	public Image musicOff;
	public Image sfxOff;

	public Toggle toggleMusic;
	public Toggle toggleSound;

	public Slider sliderMusic;
	public Slider sliderSound;

	private float lastPlay = 0;
	void Start () {
		toggleMusic.enabled = Config.MusicOn;
		toggleSound.enabled = Config.SoundOn;
		sliderMusic.value = Config.MusicVolume;
		sliderSound.value = Config.SoundVolume;
	}
	
	public override void OnYesClick()
	{
		SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Click);
		PlayerPrefs.Save();
		base.OnYesClick();
	}

	public void MusicToggle(bool on)
	{
		toggleMusic.enabled |= on;
		Config.MusicOn = on;
		SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Click);
	}

	public void SoundToggle(bool on)
	{
		toggleSound.enabled |= on;
		Config.SoundOn = on;
        SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Click);
    }

	public void MusicVolume(float vol)
	{
		Config.MusicVolume = (int)vol;
		PlayMusic();
	}

    public void SoundVolume(float vol)
    {
        Config.SoundVolume = (int)vol;
        PlaySound();
    }

    private void PlayMusic()
    {
        if (Time.realtimeSinceStartup - lastPlay > 0.1f)
        {
            lastPlay = Time.realtimeSinceStartup;
            SoundManager.Instance.PlayMusic(SoundDefine.Music_Login, false);
        }
    }

    private void PlaySound()
	{
		if (Time.realtimeSinceStartup - lastPlay > 0.1f)
		{
			lastPlay = Time.realtimeSinceStartup;
			SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Click);
		}
	}

    public void OnColseWindow()
	{
		SoundManager.Instance.PlayMusic(User.Instance.CurrentMapData.Music, true);

		Close();
	}
}
