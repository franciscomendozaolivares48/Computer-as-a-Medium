using UnityEngine;
using System.Collections;
/// <summary>
/// Week 13: PArt of Task 2. This is the actual Health Pack Spawner. Based on the Enemy spawner script.
/// </summary>
public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;

    // Like with SpawnEnemy, healhpacks can appear a little before the margins
    public float spawnRangeX = 8.5f;
    public float spawnRangeY = 4.5f;

    // Random spawn time ranges
    public float minSpawnTime = 2f;
    public float maxSpawnTime = 8f;

    // Most packs allowed on the map at once
    public int maxHealthPacks = 3;

    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnHealthPacks());
    }

    IEnumerator SpawnHealthPacks()
    {
        while (isSpawning == true)
        {
            // random wait between spawns
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));

            // Only spawn if there's room for another pack
            if (transform.childCount < maxHealthPacks)
            {
                Spawn();
            }
        }
    }

    void Spawn()
    {
        // random spawning positions
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        // Spawned as a child of this object so we can count how many exist
        Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity, transform);
    }

    // Draws the spawn area as a green box in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnRangeX * 2f, spawnRangeY * 2f, 0f));
    }
}
