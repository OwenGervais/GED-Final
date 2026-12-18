using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = new Vector2(Input.GetAxisRaw("Horizontal"), 0);

        movement.Normalize();

        movement = new Vector3(movement.x * speed, 0f, 0f);

        rb.linearVelocity = movement;

    }
}
