using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] asteroidPrefabs; // put your 3 prefabs here

    [Header("Arena Half Size")]
    public float arenaX = 8f;
    public float arenaY = 4f;

    [Header("Difficulty")]
    public float startInterval = 1.4f;
    public float minInterval = 0.4f;
    public float startSpeed = 2f;
    public float maxSpeed = 6f;
    public float timeToMaxDifficulty = 30f; // noticeable by 30s

    bool spawning = true;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (spawning)
        {
            float t = Mathf.Clamp01(Time.timeSinceLevelLoad / timeToMaxDifficulty);
            float interval = Mathf.Lerp(startInterval, minInterval, t);
            float speed = Mathf.Lerp(startSpeed, maxSpeed, t);

            SpawnOne(speed);
            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnOne(float speed)
    {
        if (asteroidPrefabs.Length == 0) return;

        GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];

        Vector2 pos;
        int edge = Random.Range(0, 4); // 0=L,1=R,2=B,3=T

        if (edge == 0) pos = new Vector2(-arenaX, Random.Range(-arenaY, arenaY));
        else if (edge == 1) pos = new Vector2(arenaX, Random.Range(-arenaY, arenaY));
        else if (edge == 2) pos = new Vector2(Random.Range(-arenaX, arenaX), -arenaY);
        else pos = new Vector2(Random.Range(-arenaX, arenaX), arenaY);

        Vector2 dir = ((Vector2.zero) - pos).normalized; // move inward

        GameObject a = Instantiate(prefab, pos, Quaternion.identity);
        a.GetComponent<Asteroid>().Init(dir, speed, arenaX, arenaY, this);
    }

    public void StopSpawning()
    {
        spawning = false;
        StopAllCoroutines();
    }
}