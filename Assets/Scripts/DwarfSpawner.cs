using UnityEngine;

public class DwarfSpawner : MonoBehaviour
{
    public GameObject dwarfPrefab;

    [Header("Spawn Timing & Position")]
    public float minSpawnTime = 3f;
    public float maxSpawnTime = 6f;
    public float extraRightOffset = 2f;
    public float spawnY = -2f;

    private float timer;
    private float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            SpawnDwarf();
            timer = 0f;
            nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
        }
    }

    void SpawnDwarf()
    {
        Camera cam = Camera.main;
        //cam.transform.position.x will be dead center, cam.orthographicSize is middle of the screen to the top
        //so half the height. Multiply that by the aspect ration (and add it to the center x) to get the right edge of the screen
        float rightEdgeX = cam.transform.position.x + (cam.orthographicSize * cam.aspect);

        Vector3 spawnPos = new Vector3(rightEdgeX + extraRightOffset, spawnY, 0f);
        //3rd param means no rotation basically. Keep the dwarves upright
        Instantiate(dwarfPrefab, spawnPos, Quaternion.identity);
    }
}