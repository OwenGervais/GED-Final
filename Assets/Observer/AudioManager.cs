using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private PlayerLives _playerLives;

        [SerializeField] private EventReference _deathSound;

        [SerializeField] private EventReference _damageSound;

        [SerializeField] private EventReference _fireSound;

        private void OnEnable()
        {
            _playerLives.OnLivesChanged += PlayDeathSound;
        }

        private void OnDisable()
        {
            _playerLives.OnLivesChanged -= PlayDeathSound;
        }

        private void PlayDeathSound(int currentLives)
        {
            EventInstance soundToPlay = RuntimeManager.CreateInstance(_damageSound);
            if (currentLives < 0)
            {
                soundToPlay = RuntimeManager.CreateInstance(_deathSound);
            }

            soundToPlay.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
            soundToPlay.start();
            soundToPlay.release();
        }

        public void PlayFireSound()
        {
            EventInstance soundToPlay = RuntimeManager.CreateInstance(_fireSound);
            soundToPlay.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position));
            soundToPlay.start();
            soundToPlay.release();
        }
    }
}