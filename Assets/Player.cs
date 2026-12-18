using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private float speed = 1.5f;
        private Rigidbody2D rb;

        [SerializeField] private PlayerLives _playerLives;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
            Vector2 movement = new Vector2(Input.GetAxisRaw("Horizontal") * speed, 0);

            rb.linearVelocity = movement;

            transform.position = new Vector2(Mathf.Clamp(transform.position.x, -3.5f, 3.5f), transform.position.y);

        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Enemy Bullet"))
            {
                if (_playerLives != null)
                {
                    _playerLives.TakeDamage();
                }
            }
        }
    }
}