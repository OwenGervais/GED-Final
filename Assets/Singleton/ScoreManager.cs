using TMPro;
using UnityEngine;

namespace Patterns.Creational.Singleton
{
    public class ScoreManager : Singleton<ScoreManager>
    {
        [SerializeField] private TextMeshPro scoreText;

        private int currentScore;

        private void Awake()
        {
            scoreText = GameObject.Find("Score Text")?.GetComponent<TextMeshPro>();
            currentScore = 0;
        }

        public void UpdateScore(int points)
        {
            currentScore += points;
            Debug.Log($"Score updated by {points} points");
            UpdateText();
        }

        private void UpdateText()
        {
            if (scoreText != null) scoreText.SetText("{0:000000000}", currentScore);
            else { scoreText = GameObject.Find("Score Text")?.GetComponent<TextMeshPro>(); UpdateText(); }
        }
    }

    // From another script:
    // ScoreManager.Instance.UpdateScore(100);
}