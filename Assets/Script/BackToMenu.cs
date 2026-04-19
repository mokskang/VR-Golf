using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BackToMenu : MonoBehaviour
{
    public GameObject[] mainMenuItems;
    public GameObject[] levelItems;

    private XRGrabInteractable grabInteractable;

    void OnEnable()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrabbed);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        StartCoroutine(SwitchToMainMenu());
    }

    IEnumerator SwitchToMainMenu()
    {
        yield return new WaitForSeconds(0.5f);

        foreach (var item in levelItems)
        {
            item.SetActive(false);
        }

        foreach (var item in mainMenuItems)
        {
            item.SetActive(true);
        }
    }

    void OnDisable()
    {
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
    }
}