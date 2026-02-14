using System;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float turnSpeed = 180f; // deg/sec
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;

    [Header("Shooting")]
    public ObjectPool pool;
    public float bulletSpawnOffset = 0.8f;

    [Header("VFX / SFX")]
    public ParticleSystem boomParticle;
    [SerializeField] private ParticleSystem thrustParticle; // assign in inspector OR first child will be used
    [SerializeField] private AudioClip boomSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;

    private float vInput;
    private float hInput;
    private bool fireQueued;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        // fallback: first child particle if not assigned
        if (thrustParticle == null && transform.childCount > 0)
            thrustParticle = transform.GetChild(0).GetComponent<ParticleSystem>();

        if (thrustParticle != null)
            thrustParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // keep engine sound off until moving
        if (audioSource != null) audioSource.mute = true;
    }

    void Update()
    {
        vInput = Input.GetAxis("Vertical");
        hInput = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
            fireQueued = true;

        // thrust FX/SFX based on movement input
        bool thrusting = Mathf.Abs(vInput) > 0.01f;

        if (thrustParticle != null)
        {
            if (thrusting && !thrustParticle.isPlaying) thrustParticle.Play();
            else if (!thrusting && thrustParticle.isPlaying) thrustParticle.Stop();
        }

        if (audioSource != null)
            audioSource.mute = !thrusting;
    }

    void FixedUpdate()
    {
        // rotate in 2D (Z axis)
        float newAngle = rb.rotation - hInput * turnSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(newAngle);

        // forward/backward only (no sliding)
        Vector2 nextPos = rb.position + (Vector2)transform.up * (vInput * moveSpeed * Time.fixedDeltaTime);

        // clamp to arena
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
        nextPos.y = Mathf.Clamp(nextPos.y, minY, maxY);

        rb.MovePosition(nextPos);

        if (fireQueued)
        {
            Fire();
            fireQueued = false;
        }
    }

    void Fire()
    {
        if (pool == null) return;

        GameObject bullet = pool.GetPooledObject();
        if (bullet == null) return;

        bullet.transform.position = transform.position + transform.up * bulletSpawnOffset;
        bullet.transform.rotation = transform.rotation;
        bullet.SetActive(true);

        // Works with Bullet or Bullet2D as long as it has:
        // public void Launch(Vector2 dir)
        bullet.SendMessage("Launch", (Vector2)transform.up, SendMessageOptions.DontRequireReceiver);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        {
            Score score = FindAnyObjectByType<Score>();
            if (score != null) score.GameOver();

            if (boomParticle != null)
                Instantiate(boomParticle, transform.position, Quaternion.identity);

            if (boomSound != null && Camera.main != null)
            {
                AudioSource camAudio = Camera.main.GetComponent<AudioSource>();
                if (camAudio != null) camAudio.PlayOneShot(boomSound);
            }

            Destroy(gameObject);
        }
    }
}
