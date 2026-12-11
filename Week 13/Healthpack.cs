using UnityEngine;

/// <summary>
/// Week 13: Part of Task 2. I needed to mody the healthpack to work as prefab instances
/// </summary>
public class Healthpack : MonoBehaviour
{

    public int healing = 10;
    public int maxHealth = 100;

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
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (other.CompareTag("Player"))
        {
            
            // healing 
            playerHealth.health += healing;

            // in case of healing over maxHealth
            if (playerHealth.health > maxHealth)
            {
                Debug.Log("Overhealed");
                playerHealth.health = maxHealth;
            }
        
            Destroy(gameObject);
        }
    }
}
