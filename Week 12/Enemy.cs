using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    public GameObject explosion;
    public GameObject explosion2;

    public SpriteRenderer spriteRenderer;
    public Sprite enemy;
    public Sprite enemy2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Death();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemyHealth > 0)
        {
            if (other.CompareTag("Sword"))
            {
                enemyHealth -= 10;
            }
            // Task 2: Makes the Bullet Damage Enemies & Destroys them!
            if (other.CompareTag("Bullet"))
            {
                enemyHealth -= 10;
                Destroy(other.gameObject);
            }
        }
    }

    void Death()
    {
        if (enemyHealth <= 0)
        {
            StartCoroutine(DeathExplosion());
            StartCoroutine(DeathAnimation());


        }
    }
    IEnumerator DeathExplosion()
    {
        Vector3 spawnPosition = transform.position;

        Destroy(Instantiate(explosion2, spawnPosition, Quaternion.identity), 1f);
        Destroy(Instantiate(explosion, spawnPosition, Quaternion.identity), 2f);

        yield return new WaitForSeconds(1f);




    }
    IEnumerator DeathAnimation()
    {
        spriteRenderer.sprite = enemy2;
        yield return new WaitForSeconds(1f);

        yield return new WaitForSeconds(1f);

        Destroy(gameObject);

    }


}
