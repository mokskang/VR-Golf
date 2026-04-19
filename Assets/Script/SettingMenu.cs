using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingMenu : MonoBehaviour
{
    [Header("UI References")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Button closeButton;
    public Button quitButton;
    public Button replayButton;    
    public Button mainMenuButton;

    void OnEnable()
    {
        bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        closeButton.onClick.AddListener(ClosePanel);

        if (replayButton != null)
            replayButton.onClick.AddListener(Replay);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (AudioManager.instance != null)
        {
            bgmSlider.value = AudioManager.instance.bgmVolume;
            sfxSlider.value = AudioManager.instance.sfxVolume;
        }
    }

    void OnDisable()
    {
        bgmSlider.onValueChanged.RemoveListener(OnBGMChanged);
        sfxSlider.onValueChanged.RemoveListener(OnSFXChanged);
        closeButton.onClick.RemoveListener(ClosePanel);

        if (replayButton != null)
            replayButton.onClick.RemoveListener(Replay);

        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(GoToMainMenu);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);
    }

    void OnBGMChanged(float value)
    {
        AudioManager.instance?.SetBGMVolume(value);
    }

    void OnSFXChanged(float value)
    {
        AudioManager.instance?.SetSFXVolume(value);
    }

    void ClosePanel()
    {
        gameObject.SetActive(false);
    }

    void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

}