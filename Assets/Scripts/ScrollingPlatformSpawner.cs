using UnityEngine;

public class LogSpawner : MonoBehaviour
{
    public GameObject logPrefab;
    public float scrollSpeed = 5f;

    [Header("Spawn Distance & Position")]
    public float minSpawnDistance = 8f;
    public float maxSpawnDistance = 15f;
    public float spawnX = 12f;
    public float minY = -1f;
    public float maxY = 1.5f;

    private float distanceWalked = 0f;
    private float nextSpawnDistance;

    void Start()
    {
        nextSpawnDistance = Random.Range(minSpawnDistance, maxSpawnDistance);
    }

    void Update()
    {
        //Only count distance when the player is actively walking right
        if (PlayerMovement.HorizontalInput > 0)
        {
            distanceWalked += PlayerMovement.HorizontalInput * scrollSpeed * Time.deltaTime;

            if (distanceWalked >= nextSpawnDistance)
            {
                SpawnLog();
                distanceWalked = 0f;
                nextSpawnDistance = Random.Range(minSpawnDistance, maxSpawnDistance);
            }
        }
    }

    void SpawnLog()
    {
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(spawnX, randomY, 0f);
        Instantiate(logPrefab, spawnPos, Quaternion.identity);
    }
}