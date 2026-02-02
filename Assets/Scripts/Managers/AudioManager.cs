using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
[AutoInitManager(InitOrder = 12)]
public class AudioManager : MonoSingleton<AudioManager>,IManager
{
    [Header("音量")]
    [SerializeField, Range(0f, 1f)] private float mainVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float bgmVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    
    [Header("全部声音")]
    public Dictionary<string, AudioClip> audiosDic;
    
    
    [Header("现在声音")]
    [SerializeField]private AudioSource bgmSource;
    [SerializeField]private AudioSource sfxSource;

    private string audioPath = "Audios";
    #region 公共属性
    /// <summary>
    /// 主音量 (0-1)
    /// </summary>
    public float MainVolume
    {
        get => mainVolume;
        set
        {
            mainVolume = Mathf.Clamp01(value);
            UpdateVolume();
        }
    }

    /// <summary>
    /// 背景音乐音量 (0-1)
    /// </summary>
    public float BGMVolume
    {
        get => bgmVolume;
        set
        {
            bgmVolume = Mathf.Clamp01(value);
            UpdateVolume();
        }
    }

    /// <summary>
    /// 音效音量 (0-1)
    /// </summary>
    public float SFXVolume
    {
        get => sfxVolume;
        set
        {
            sfxVolume = Mathf.Clamp01(value);
            UpdateVolume();
        }
    }
    #endregion
    
    #region Inside

    public void InitManager()
    {
        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.outputAudioMixerGroup = Resources.Load<AudioMixer>("Audios/AuidoMixers/BGMMixer").outputAudioMixerGroup;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.outputAudioMixerGroup = Resources.Load<AudioMixer>("Audios/AuidoMixers/SFXMixer").outputAudioMixerGroup;
        
        audiosDic = new Dictionary<string, AudioClip>();
        LoadAllSounds();
        UpdateVolume();
        
    }

    private void LoadAllSounds()
    {
        // 使用LoadAll加载Audio文件夹下的所有音频资源
        AudioClip[] audioClips = Resources.LoadAll<AudioClip>(audioPath);

        if (audioClips == null || audioClips.Length == 0)
        {
            Debug.LogWarning($"在路径Resources/{audioPath}下未找到任何音频文件");
            return;
        }

        foreach (AudioClip clip in audioClips)
        {
            if (clip != null)
            {
                string clipName = clip.name;
                if (!audiosDic.ContainsKey(clipName))
                {
                    audiosDic.Add(clipName, clip);
                    Debug.Log($"成功加载音效: {clipName}");
                }
                else
                {
                    Debug.LogWarning($"有重复音效文件: {clipName}");
                }
            }
        }
    }
    private void UpdateVolume()
    {
        if (bgmSource != null)
            bgmSource.volume = mainVolume * bgmVolume;

        if (sfxSource != null)
            sfxSource.volume = mainVolume * sfxVolume;
    }
    #endregion
    
    #region OutSide

    public void PlaySFX(string name,bool isWait = false)
    {
        AudioClip clip = audiosDic[name];
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume * mainVolume);
        }
    }
    public void PlayBGM(string name)
    {
        AudioClip clip = audiosDic[name];
        if (clip == null) return;
        //没有这个音乐
        if (!audiosDic.ContainsKey(name))
        {
            return;
        }
        
        // 正在播放相同的音乐
        if (bgmSource.clip == clip && bgmSource.isPlaying)
        {
            return;
        }

        Debug.Log($"{name}开始播放");
        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.Play();
        
    }

    public void StopBGM(bool isFade)
    {
        bgmSource.Stop();
    }
    
    #endregion
    

}


