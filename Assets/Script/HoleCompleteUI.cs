using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HoleCompleteUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject completePanel;
    public Button mainMenuButton;
    public Button replayButton;

    void Start()
    {
        completePanel.SetActive(false);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        if (replayButton != null)
            replayButton.onClick.AddListener(Replay);
    }

    public void ShowCompleteUI()
    {
        completePanel.SetActive(true);
    }

    void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}