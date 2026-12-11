using Unity.Burst.Intrinsics;
using UnityEngine;
using System.Collections;

/// <summary>
/// Week 13: Task 1, This Stop button Stops the Spawner for 10 seconds!
/// </summary>
public class Stopbutton : MonoBehaviour
{
    public SpawnEnemy spawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;

            // gameObject.SetActive(false);
            StartCoroutine(Stopspawn());
            

        }
    }
    IEnumerator Stopspawn()
    {
        spawner.isSpawning = false;
        yield return new WaitForSeconds(10f);
        spawner.isSpawning = true;
        Destroy(gameObject);

    }
}
