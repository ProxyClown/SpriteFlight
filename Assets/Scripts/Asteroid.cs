using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Asteroid : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpawnManager spawner;

    private float arenaX, arenaY;
    private float outPadding = 1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    public void Init(Vector2 dir, float speed, float ax, float ay, SpawnManager manager)
    {
        arenaX = ax;
        arenaY = ay;
        spawner = manager;

        rb.linearVelocity = dir * speed; // use velocity for broad Unity compatibility
    }

    void Update()
    {
        Vector2 p = transform.position;
        if (Mathf.Abs(p.x) > arenaX + outPadding || Mathf.Abs(p.y) > arenaY + outPadding)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Bullet detection (works even if collider is on child)
        Bullet bullet = other.GetComponent<Bullet>() ?? other.GetComponentInParent<Bullet>();
        if (bullet != null)
        {
            bullet.gameObject.SetActive(false); // return to pool
            Destroy(gameObject);                // destroy asteroid
            return;
        }

        if (other.CompareTag("Player"))
        {
            Debug.Log("GAME OVER");
            if (spawner != null) spawner.StopSpawning();
        }
    }
}