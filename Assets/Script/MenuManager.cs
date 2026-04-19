using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void OnPlayPressed()
    {
        SceneManager.LoadScene("GolfCourse");
        Debug.Log("Golf Course Pressed");
    }

    public void OnDessertCityPressed()
    {
        SceneManager.LoadScene("DessertCity");
        Debug.Log("Golf Course Pressed");
    }

    public void OnFourSeasonsPressed()
    {
        SceneManager.LoadScene("FourSeason");
        Debug.Log("Four Season pressed");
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
