using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private const string BestScoreKey = "BestScore";

    public static ScoreManager instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public int bestScore;
    public float score;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
        bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public void AddScore(float amount)
    {
        score += amount;
        UpdateBestScore();
        UpdateScoreUI();
    }

    private void UpdateBestScore()
    {
        int currentScore = (int)score;
        if (currentScore <= bestScore)
            return;

        bestScore = currentScore;
        PlayerPrefs.SetInt(BestScoreKey, bestScore);
        PlayerPrefs.Save();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString("0");

        if (bestScoreText != null)
            bestScoreText.text = bestScore.ToString();
    }
}
