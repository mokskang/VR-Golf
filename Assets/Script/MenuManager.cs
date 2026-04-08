using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OnPlayPressed()
    {
        SceneManager.LoadScene("GolfCourse");
        Debug.Log("Golf Course Pressed");
    }

    public void OnTutorialPressed()
    {
        SceneManager.LoadScene("Tutorial");
        Debug.Log("Tutorial pressed");
    }

    public void OnSettingsPressed()
    {
        Debug.Log("Settings pressed");
    }
}
