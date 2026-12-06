using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject dwarfPrefab;
    public GameObject wizardPrefab;
    public int dwarvesPerWizard = 5;

    [Header("Spawn Timing & Position")]
    public float minSpawnTime = 3f;
    public float maxSpawnTime = 6f;
    public float extraRightOffset = 2f;
    public float spawnY = -2f;

    private float timer;
    private float nextSpawnTime;
    private int dwarfCount = 0;

    void Start()
    {
        nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            SpawnEnemy();
            timer = 0f;
            nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
        }
    }

    void SpawnEnemy()
    {
        Camera cam = Camera.main;
        //cam.transform.position.x will be dead center, cam.orthographicSize is middle of the screen to the top
        //so half the height. Multiply that by the aspect ration (and add it to the center x) to get the right edge of the screen
        float rightEdgeX = cam.transform.position.x + (cam.orthographicSize * cam.aspect);
        Vector3 spawnPos = new Vector3(rightEdgeX + extraRightOffset, spawnY, 0f);

         if (dwarfCount < dwarvesPerWizard)
        {
            //3rd param means no rotation basically. Keep the enemy upright
            Instantiate(dwarfPrefab, spawnPos, Quaternion.identity);
            dwarfCount++;
        }
        else
        {
            //3rd param means no rotation basically. Keep the enemy upright
            Instantiate(wizardPrefab, spawnPos, Quaternion.identity);
            //Reset the counter for the next batch of 5 dwarves
            dwarfCount = 0; 
        }
    }
}