using System;
using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class PlayerLives : MonoBehaviour
    {
        public event Action<int> OnLivesChanged;

        [SerializeField] private int _maxLives = 3;
        private int _currentLives;

        private void Awake()
        {
            _currentLives = _maxLives;
        }

        public void TakeDamage()
        {
            _currentLives--;

            Debug.Log($"Player took damage. Current lives: {_currentLives}");

            OnLivesChanged?.Invoke(_currentLives);
            
            if (_currentLives < 0) Destroy(gameObject);
        }
    }
}