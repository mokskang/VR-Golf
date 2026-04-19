using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    public Renderer fadeQuad;
    public GameObject settingPanel;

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
        settingPanel.SetActive(true);
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        Material mat = fadeQuad.material;
        float timer = 0f;

        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            Color c = mat.color;
            c.a = timer / 0.5f;
            mat.color = c;
            yield return null;
        }

        Color final_c = mat.color;
        final_c.a = 1f;
        mat.color = final_c;

        SceneManager.LoadScene(sceneName);
    }

}
