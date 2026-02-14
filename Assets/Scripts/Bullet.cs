using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 14f;
    public float lifeTime = 2f;
    public float arenaX = 9f;
    public float arenaY = 5f;

    Rigidbody2D rb;
    float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Launch(Vector2 dir)
    {
        timer = 0f;
        rb.linearVelocity = Vector2.zero; // use rb.velocity if needed
        rb.angularVelocity = 0f;
        rb.linearVelocity = dir.normalized * speed;
    }

    void Update()
    {
        timer += Time.deltaTime;

        Vector2 p = transform.position;
        bool outOfBounds = Mathf.Abs(p.x) > arenaX || Mathf.Abs(p.y) > arenaY;

        if (timer >= lifeTime || outOfBounds)
            gameObject.SetActive(false); // return to pool
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Bullet")) return;
        gameObject.SetActive(false); // return to pool on hit
    }

    void OnDisable()
    {
        rb.linearVelocity = Vector2.zero; // use rb.velocity if needed
        rb.angularVelocity = 0f;
    }
}