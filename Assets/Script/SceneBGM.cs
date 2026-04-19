using UnityEngine;
using System.Collections;

public class SceneBGM : MonoBehaviour
{
    public AudioClip bgmClip;
    [Range(0, 1)] public float defaultVolume = 0.5f;

    IEnumerator Start()
    {
        
        yield return null;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.SetBGMVolume(defaultVolume);
            AudioManager.instance.PlayBGM(bgmClip);
            Debug.Log($"SceneBGM playing: {bgmClip.name}, volume: {defaultVolume}");
        }
        else
        {
            Debug.Log("AudioManager instance is null!");
        }
    }
}