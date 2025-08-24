using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Audio;

namespace Managers
{
    internal class SoundManager : MonoSingleton<SoundManager>
    {
        public AudioMixer audioMixer;
        public AudioSource musicAudioSource;
        public AudioSource soundAudioSource;

        public const string MusicPath = "Music/";
        public const string SoundPath = "Sound/";

        private bool musicOn;
        private bool soundOn;

        private int musicVolume;
        private int soundVolume;
        public bool MusicOn 
        {
            get { return musicOn; }
            set 
            {
                musicOn = value;
                MusicMute(!musicOn);
            }
        }
        public bool SoundOn
        {
            get { return soundOn; }
            set
            {
                soundOn = value;
                SoundMute(!soundOn);
            }
        }

        public int MusicVolume
        {
            get { return musicVolume; }
            set
            {
                if (musicVolume != value)
                {
                    musicVolume = value;
                    if (musicOn) SetVolume("MusicVolume", musicVolume);
                }
            }
        }
        public int SoundVolume
        {
            get { return soundVolume; }
            set
            {
                if (soundVolume != value)
                {
                    soundVolume = value;
                    if (soundOn) SetVolume("SoundVolume", soundVolume);
                }
            }
        }
        void Start()
        {
            MusicVolume = Config.MusicVolume;
            SoundVolume = Config.SoundVolume;
            MusicOn = Config.MusicOn;
            SoundOn = Config.SoundOn;
        }

        public void MusicMute(bool mute)
        {
            SetVolume("MusicVolume", mute ? 0 : musicVolume);
        }

        public void SoundMute(bool mute)
        {
            SetVolume("SoundVolume", mute ? 0 : soundVolume);
        }

        private void SetVolume(string name, int value)
        {
            float volume = value * 0.5f - 50f;
            audioMixer.SetFloat(name, volume);
        }

        public void PlayMusic(string name, bool stop)
        {
            AudioClip clip = Resloader.Load<AudioClip>(MusicPath + name);
            if (clip == null)
            {
                Debug.LogWarningFormat("PlayMusic : {0} not existed", name);
                return;
            }
            if (musicAudioSource.isPlaying && stop)
            {
                musicAudioSource.Stop();
            }

            if (musicAudioSource.clip != clip)
            {
                musicAudioSource.clip = clip;
                musicAudioSource.Play();
            }
        }

        public void PlaySound(string name)
        {
            AudioClip clip = Resloader.Load<AudioClip>(SoundPath + name);
            if (clip == null)
            {
                Debug.LogWarningFormat("PlaySound : {0} not existed", name);
                return;
            }
            if (soundAudioSource.isPlaying)
            {
                soundAudioSource.Stop();
            }

            soundAudioSource.clip = clip;
            soundAudioSource.PlayOneShot(clip);
        }

        public void StopMusic()
        {
            musicAudioSource.Stop();
        }

        protected void PlayClipOnAudioSource(AudioSource source, AudioClip clip, bool isLoop)
        {

        }
    }
}
