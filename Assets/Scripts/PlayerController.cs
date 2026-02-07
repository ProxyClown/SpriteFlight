using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public ParticleSystem boomParticle;
    public float thrustForce = 1f;
    private Rigidbody2D rb;
    private ParticleSystem thrustParticle;
    private AudioSource audioSource;
    [SerializeField] private AudioClip boomSound;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        thrustParticle = transform.GetChild(0).GetComponent<ParticleSystem>();
        thrustParticle.Stop();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector2 direction = (mousePos - transform.position).normalized;
        transform.up = direction;
            
        if (Mouse.current.leftButton.isPressed)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                thrustParticle.Play();
                audioSource.mute = false;

            }

            rb.AddForce(direction * thrustForce);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            thrustParticle.Stop();
            audioSource.mute = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        FindAnyObjectByType<Score>().GameOver();
        Instantiate(boomParticle, transform.position, Quaternion.identity);
        Camera.main.gameObject.GetComponent<AudioSource>().PlayOneShot(boomSound);
        Destroy(gameObject);
        
    }
}
