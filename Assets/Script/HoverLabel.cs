using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HoverLabel : MonoBehaviour
{
    public GameObject label;  // 悬浮文字的 GameObject

    private XRGrabInteractable grabInteractable;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.hoverEntered.AddListener(OnHoverEnter);
        grabInteractable.hoverExited.AddListener(OnHoverExit);

        label.SetActive(false);  // 一开始隐藏
    }

    void OnHoverEnter(HoverEnterEventArgs args)
    {
        label.SetActive(true);
    }

    void OnHoverExit(HoverExitEventArgs args)
    {
        label.SetActive(false);
    }

    void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.hoverEntered.RemoveListener(OnHoverEnter);
            grabInteractable.hoverExited.RemoveListener(OnHoverExit);
        }
    }
}