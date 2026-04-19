using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TrophyStats : MonoBehaviour
{
    [Header("UI")]
    public GameObject statsPanel;
    public TextMeshProUGUI statsText;

    [Header("Levels")]
    public string[] levelNames;
    private XRGrabInteractable grabInteractable;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.hoverEntered.AddListener(OnHover);
            grabInteractable.hoverExited.AddListener(OnHoverExit);
        }

        statsPanel.SetActive(false);
    }

    void OnHover(HoverEnterEventArgs args)
    {
        UpdateStats();
        statsPanel.SetActive(true);
    }

    void OnHoverExit(HoverExitEventArgs args)
    {
        statsPanel.SetActive(false);
    }

    void UpdateStats()
    {
        string display = "=== Records ===\n\n";
        int totalScore = 0;

        foreach (string level in levelNames)
        {
            int score = PlayerPrefs.GetInt(level + "_score", 0);
            display += $"{level}: {score} holes\n";
            totalScore += score;
        }

        display += $"\nTotal: {totalScore} holes";
        statsText.text = display;
    }

    void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.hoverEntered.RemoveListener(OnHover);
            grabInteractable.hoverExited.RemoveListener(OnHoverExit);
        }
    }
}
