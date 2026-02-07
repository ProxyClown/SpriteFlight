using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Obstacle : MonoBehaviour
{
    public float minSize, maxSize;
    public float minSpeed, maxSpeed;
    private Rigidbody2D rb;
    private void Start()
    {
        float size = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(size, size, 1f);
        rb = GetComponent<Rigidbody2D>();
        Vector2 forceVector = new Vector2(Random.Range(-1, 1), Random.Range(1, 1)).normalized;
        rb.AddForce(forceVector * Random.Range(minSpeed,maxSpeed), ForceMode2D.Impulse);
    }
}