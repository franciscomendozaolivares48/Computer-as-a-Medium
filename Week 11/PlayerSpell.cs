using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpell : MonoBehaviour
{
    public Animator animator;
    public PlayerMana playerMana;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Cast();
    }

    void Cast()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            animator.SetBool("cast", true);
            playerMana.mana -= 10;

        }
        else
        {
            animator.SetBool("cast", false);
        }
    }
}
