using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabSound : MonoBehaviour
{
    private XRGrabInteractable grab;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(OnGrab);
            grab.selectExited.AddListener(OnRelease);
        }
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        AudioManager.instance?.PlaySFX(
            AudioManager.instance.grabSound, transform.position);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        AudioManager.instance?.PlaySFX(
            AudioManager.instance.dropSound, transform.position);
    }

    void OnCollisionEnter(Collision collision)
    {
        AudioManager.instance?.PlaySFX(
            AudioManager.instance.dropSound, transform.position);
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
