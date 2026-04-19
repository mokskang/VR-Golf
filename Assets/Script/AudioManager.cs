using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Volume")]
    [Range(0, 1)] public float bgmVolume = 1f;
    [Range(0, 1)] public float sfxVolume = 1f;

    [Header("SFX Clips")]
    public AudioClip grabSound;
    public AudioClip dropSound;
    public AudioClip hitSound;
    public AudioClip holeSound;

    private AudioSource bgmSource;
    private List<AudioSource> sceneSFXSources = new List<AudioSource>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            
            bgmSource = GetComponent<AudioSource>();
            if (bgmSource == null)
                bgmSource = gameObject.AddComponent<AudioSource>();

            bgmSource.loop = true;
            bgmSource.volume = bgmVolume;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;
        bgmSource.clip = clip;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    
    public void StopBGM()
    {
        bgmSource.Stop();
    }

    
    public void PlaySFX(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, sfxVolume);
    }

    
    public void RegisterSFXSource(AudioSource source)
    {
        if (source != null && !sceneSFXSources.Contains(source))
        {
            sceneSFXSources.Add(source);
            source.volume = sfxVolume;
        }
    }

    // BGM 音量
    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;
        if (bgmSource != null)
            bgmSource.volume = bgmVolume;
    }

    // SFX 音量
    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;

        
        sceneSFXSources.RemoveAll(s => s == null);
        foreach (AudioSource s in sceneSFXSources)
            s.volume = sfxVolume;
    }

  
}