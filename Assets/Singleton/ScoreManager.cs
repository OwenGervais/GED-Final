using TMPro;
using UnityEngine;

namespace Patterns.Creational.Singleton
{
    public class ScoreManager : Singleton<ScoreManager>
    {
        [SerializeField] private TextMeshPro scoreText;
        [SerializeField] private TextMeshPro highScoreText;

        private int currentScore;
        private int highScore;

        public void Awake()
        {
            scoreText = GameObject.Find("Score Text")?.GetComponent<TextMeshPro>();
            highScoreText = GameObject.Find("High Score Text")?.GetComponent<TextMeshPro>();
            currentScore = 0;
            highScore = 100;
            UpdateScoreText();
            UpdateHighScoreText();
        }

        public void UpdateScore(int points)
        {
            currentScore += points;
            Debug.Log($"Score updated by {points} points");
            UpdateScoreText();

            if (currentScore > highScore)
            {
                highScore = currentScore;
                UpdateHighScoreText();
            }
        }

        private void UpdateScoreText()
        {
            if (scoreText != null) scoreText.SetText("{0:00000000}", currentScore);
            else { scoreText = GameObject.Find("Score Text")?.GetComponent<TextMeshPro>(); UpdateScoreText(); }
        }

        private void UpdateHighScoreText()
        {
            if (highScoreText != null) highScoreText.SetText("{0:00000000}", highScore);
            else { highScoreText = GameObject.Find("High Score Text")?.GetComponent<TextMeshPro>(); UpdateHighScoreText(); }
        }
    }

    // From another script:
    // ScoreManager.Instance.UpdateScore(100);
}