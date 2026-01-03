using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestText;

    float score;
    float best;

    void Start()
    {
        best = PlayerPrefs.GetFloat("BestScore", 0);
    }

    void Update()
    {
        score += Time.deltaTime;

        if (score > best)
        {
            best = score;
            PlayerPrefs.SetFloat("BestScore", best);
        }

        scoreText.text = "Score: " + Mathf.FloorToInt(score);
        bestText.text = "Best: " + Mathf.FloorToInt(best);
    }
}
