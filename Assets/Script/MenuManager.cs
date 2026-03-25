using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OnPlayPressed()
    {
        SceneManager.LoadScene("GolfCourse");
    }

    public void OnTutorialPressed()
    {
        Debug.Log("Tutorial pressed");
    }

    public void OnSettingsPressed()
    {
        Debug.Log("Settings pressed");
    }
}
