
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;

    private int currentScore = 0;

    void Start()
    {
        UpdateScoreText();
    }

    // Establece una puntuación concreta.
    public void UpdateScore(int score)
    {
        currentScore = score;
        UpdateScoreText();
    }

    // Añade puntos a la puntuación acumulada.
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = currentScore.ToString("00000");
    }
}
