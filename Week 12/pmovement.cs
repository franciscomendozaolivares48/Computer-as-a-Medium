using UnityEngine;
using UnityEngine.InputSystem;

public class PMovement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;
    public Rigidbody2D rb;

    public SpriteRenderer spriteRenderer;

    public Sprite cellup;
    public Sprite cellown;
    public Sprite celleft;
    public Sprite cellight;

    public GameObject Weapon;

    // Task 1: Weapon Rotations
    public Transform Weapondata;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    void Movement()
    {

        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.sprite = celleft;
            Weaponturn(180f);
            //Weapon.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            spriteRenderer.sprite = cellight;
            Weaponturn(0f);
            //Weapon.transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            speedX = 0;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            spriteRenderer.sprite = cellup;
            Weaponturn(90f);
            // Weapondata.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            spriteRenderer.sprite = cellown;
            Weaponturn(-90f);
            // Weapondata.transform.localRotation = Quaternion.Euler(0f, 0f, 270f);

        }
        else
        {
            speedY = 0;
        }

        rb.linearVelocity = new Vector2(speedX, speedY);
    }

    void Weaponturn(float angle)
    {
        Weapondata.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
