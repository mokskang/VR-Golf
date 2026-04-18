using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabSound : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip grabSound;     // 抓取音效
    public AudioClip releaseSound;  // 释放音效

    private AudioSource audioSource;
    private XRGrabInteractable grab;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.spatialBlend = 1f;  // 3D 音效

        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(OnGrab);
            grab.selectExited.AddListener(OnRelease);
        }
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        if (grabSound != null)
            audioSource.PlayOneShot(grabSound);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (releaseSound != null)
            audioSource.PlayOneShot(releaseSound);
    }

    void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
        }
    }
}
