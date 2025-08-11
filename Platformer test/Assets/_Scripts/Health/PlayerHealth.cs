using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header ("Health")]
    [SerializeField] private float startingHealth;

    [Header ("iFrames")]
    [SerializeField] private float iFramesDuration; // Duration of invincibility frames
    [SerializeField] private float numberOfFlashes; // Cooldown before the next invincibility frames can be triggered

    public float currentHealth { get; private set; }
    public bool isDamaged { get; private set; } = false;// Check if the player is currently damaged
    private bool isInvulnerable = false;// Check if the player is currently invulnerable

    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable)
            return; //gabisa kena damage selama invulnerable

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);
        
        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            
            StartCoroutine(Invunerability()); // IEnumerator harus dipanggil sama StartCoroutine
        }
        else
        {
            anim.SetTrigger("die");
        }
        
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            heal(10); // Example damage value, replace with actual damage logic
        }
        if (isInvulnerable)
        {
            isDamaged = true; // Set isDamaged to true when taking damage
        }
    }

    public void heal(float healAmount)
    {
        if (currentHealth > 0)
        {
            currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, startingHealth);
        }
    }

    private IEnumerator Invunerability()
    {
        isInvulnerable = true; // Set invulnerable state to true
        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);
            yield return new WaitForSeconds(iFramesDuration/numberOfFlashes);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration/numberOfFlashes);
        }
        print("coroutine end");
        isInvulnerable = false;
        isDamaged = false; // Reset isDamaged after invulnerability ends
    }
}
