using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GrabMenuItem : MonoBehaviour
{
    public MenuManager menuManager;

    public enum MenuAction { Play, Tutorial, Settings, DessertCity, FourSeason}
    public MenuAction action;

    private XRGrabInteractable grabInteractable;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrabbed);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        switch (action)
        {
            case MenuAction.Play:
                menuManager.OnPlayPressed();
                break;
            case MenuAction.DessertCity:
                menuManager.OnDessertCityPressed();
                break;
            case MenuAction.FourSeason:
                menuManager.OnFourSeasonsPressed();
                break;
            case MenuAction.Tutorial:
                menuManager.OnTutorialPressed();
                break;
            case MenuAction.Settings:
                menuManager.OnSettingsPressed();
                break;
        }
    }

    void OnDestroy()
    {
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
    }
}