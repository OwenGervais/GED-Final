using Patterns.Creational.Singleton;
using UnityEngine;

namespace Patterns.Optimization.ObjectPool
{
    public class Gun : MonoBehaviour
    {
        [SerializeField] private ObjectPool _bulletPool;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _fireRate = 1f;
        private float _timer;

        private void Awake()
        {
            _timer = _fireRate;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) && _timer <= 0)
            {
                GameObject bullet = _bulletPool.Get();

                bullet.transform.position = _firePoint.position;
                bullet.transform.rotation = _firePoint.rotation;

                bullet.GetComponent<Bullet>().Init(_bulletPool);

                bullet.tag = $"{gameObject.tag} Bullet";

                ScoreManager.Instance.UpdateScore(10);

                _timer = _fireRate;
            }

            _timer -= Time.deltaTime;
        }
    }
}