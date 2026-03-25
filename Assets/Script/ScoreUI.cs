using UnityEngine;
using TMPro;
public class ScoreUI : MonoBehaviour
{
    [Header("Text References")]
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        UpdateScore(0);
    }

    public void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score}";
    }
}
