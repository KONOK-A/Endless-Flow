using System.Collections.Generic;
using UnityEngine;
using XFABManager;
using XFGameFramework;
using AudioType = Games.MainModule.Scripts.Utility.AudioType;

namespace Games.MainModule.Scripts.Controller
{
    public class AudioController : XFGameFramework.Controller
    {
        private readonly Dictionary<string, double> _nextSpellSound = new();
        private readonly Dictionary<string, AudioClip> _clips = new();

        public override void OnInit()
        {
            base.OnInit();
            AudioPlayer.RegisterAudioController(AudioType.BGM.ToString(), true);
            AudioPlayer.RegisterAudioController(AudioType.Sound.ToString(), false);
            
        }

        public void PlayBGM(string asset_name)
        {
            AudioSource audioSource = AudioPlayer.GetAuidoController(AudioType.BGM.ToString()).AudioSource;
            
            if (audioSource.clip != null && audioSource.clip.name == asset_name)
            {
                return;
            }

            AudioClip audioClip = GetClip(asset_name);
            if (audioClip == null) return;
            //最后一个参数设置为true，可以让音效只播放一次，且可同时播放多个
            AudioPlayer.Play(AudioType.BGM.ToString(), audioClip, false);
        }

        public void PlaySound(string asset_name)
        {
            AudioClip audioClip = GetClip(asset_name);
            if (audioClip == null) return;
            AudioPlayer.Play(AudioType.Sound.ToString(), audioClip, true);
        }

        internal void PreloadBattleClip(string assetName)
        {
            try
            {
                var clip = GetClip(assetName);
                if (clip && clip.loadType != AudioClipLoadType.Streaming && clip.loadState == AudioDataLoadState.Unloaded)
                    clip.LoadAudioData();
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"音效 {assetName} 未预加载：{exception.Message}");
            }
        }

        private AudioClip GetClip(string assetName)
        {
            if (_clips.TryGetValue(assetName, out var clip) && clip) return clip;
            clip = AssetBundleManager.LoadAsset<AudioClip>(Module.ProjectName, assetName);
            if (clip) _clips[assetName] = clip;
            return clip;
        }

        internal void PlaySpellSound(string assetName, float minimumInterval = 0f, float gain = 0.8f)
        {
            try
            {
                var bus = AudioPlayer.GetAuidoController(AudioType.Sound.ToString());
                if (bus == null || bus.Mute || bus.Volume <= 0f) return;
                double now = Time.unscaledTimeAsDouble;
                if (minimumInterval > 0f && _nextSpellSound.TryGetValue(assetName, out var next) && now < next)
                    return;
                var clip = GetClip(assetName);
                if (!clip) return;
                if (minimumInterval > 0f)
                    _nextSpellSound[assetName] = now + minimumInterval;
                bus.AudioSource.PlayOneShot(clip, gain);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"音效 {assetName} 未播放：{exception.Message}");
            }
        }

        public void SetBGMVolume(float amount)
        {
            XFGameFramework.AudioController music = AudioPlayer.GetAuidoController(AudioType.BGM.ToString());
            music.Volume = amount;
        }

        public void SetSFXVolume(float amount)
        {
            XFGameFramework.AudioController music = AudioPlayer.GetAuidoController(AudioType.Sound.ToString());
            music.Volume = amount;
        }

        public float GetBGMVolume()
        {
            XFGameFramework.AudioController music = AudioPlayer.GetAuidoController(AudioType.BGM.ToString());
            return music.Volume;
        }

        public float GetSFXVolume()
        {
            XFGameFramework.AudioController music = AudioPlayer.GetAuidoController(AudioType.Sound.ToString());
            return music.Volume;
        }
        public void SetMute(AudioType audioType, bool mute)
        {
            //这里设置的音效开关是持久化的
            AudioPlayer.GetAuidoController(audioType.ToString()).Mute = mute;
        }

        public bool GetMute(AudioType audioType)
        {
            return AudioPlayer.GetAuidoController(audioType.ToString()).Mute;
        }
    }
}
