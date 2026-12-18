using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private PlayerLives _playerLives;
        [SerializeField] private GameObject[] _life;

        private void OnEnable()
        {
            _playerLives.OnLivesChanged += UpdateHealthUI;
        }

        private void OnDisable()
        {
            _playerLives.OnLivesChanged -= UpdateHealthUI;
        }

        private void UpdateHealthUI(int currentLives)
        {
            for (int i = 0; i < _life.Length; i++)
            {
                _life[i].SetActive(i < currentLives);
            }
        }
    }
}