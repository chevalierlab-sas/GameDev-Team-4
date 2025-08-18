using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] public float startingHealth; // Starting health of the player or enemy

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration; // Duration of invincibility frames
    [SerializeField] private float numberOfFlashes; // Cooldown before the next invincibility frames can be triggered

    [Header("Sounds")]
    [SerializeField] private AudioClip hurtSound; // Sound to play when taking damage
    [SerializeField] private AudioClip respawnSound; // Sound to play when taking damage

    private UIManager uiManager;

    //  ======== damage and health variables ========
    public float currentHealth { get; private set; }
    public bool isDamaged { get; private set; } = false;// Check if the player is currently damaged
    private bool isInvulnerable = false;// Check if the player is currently invulnerable
    public bool dead { get; private set; } = false; // Check if the player is dead
    private float deadTime;
    private float gameOverCooldown = 1f; // Cooldown before the game over screen can be shown again



    // ======== Rigidbody2D and Animator Components ========
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        uiManager = Object.FindFirstObjectByType<UIManager>();
        deadTime = 0f;
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable)
            return; //gabisa kena damage selama invulnerable


        if (currentHealth > 0)
        {
            SoundManager.Instance.PlaySound(hurtSound); // Play hurt sound when taking damage
            currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);
            anim.SetTrigger("hurt");
            print(currentHealth + " current health left");
            StartCoroutine(Invunerability()); // IEnumerator harus dipanggil sama StartCoroutine
        }
        //else
        //{
        //    anim.SetTrigger("die");
        //    //Player
        //    //GetComponent<PlayerRespawn>().Respawn(); // Call Respawn method when health reaches zero
        //}

    }

    private void Update()
    {
        if (currentHealth <= 0 && !dead)
        {
            StartCoroutine(HandleDeath());
        }

        if (isInvulnerable)
        {
            isDamaged = true; // Set isDamaged to true when taking damage
        }

        //if(currentHealth <= 0 && !dead)
        //{
        //    deadTime += Time.deltaTime; // Increment deadTime when health is zero
        //    dead = true; // Set dead to true when health reaches zero
        //    anim.SetTrigger("die");
        //    if(GetComponentInParent<PlayerMovement>() != null)
        //    {
        //        GetComponent<PlayerMovement>().enabled = false; // Disable player movement when dead
        //        if (deadTime >= gameOverCooldown)
        //        {
        //            uiManager.GameOver(); // Show game over screen after cooldown
        //            deadTime = 0f; // Reset deadTime after showing game over screen
        //        }
        //        GetComponent<PlayerRespawn>().GetRespawn(); // Call Respawn method when health reaches zero
        //        dead = false;
        //    }

        //    if (GetComponentInParent<EnemyTest>() != null)
        //        GetComponent<EnemyTest>().Deactivate();
        //}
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
            yield return new WaitForSeconds(iFramesDuration / numberOfFlashes);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration / numberOfFlashes);
        }
        print("coroutine end");
        isInvulnerable = false;
        isDamaged = false; // Reset isDamaged after invulnerability ends
    }


    public void Respawned()
    {
        SoundManager.Instance.PlaySound(respawnSound); // Play respawn sound
        currentHealth = Mathf.Clamp(currentHealth + startingHealth, 0, startingHealth);
        anim.ResetTrigger("die"); // Trigger respawn animation
        anim.Play("Idle");
        StartCoroutine(Invunerability()); // Start invulnerability after respawn

        foreach (Behaviour component in GetComponents<Behaviour>())
            component.enabled = true; // Enable all components after respawn
    }

    private IEnumerator HandleDeath()
    {
        dead = true;
        anim.SetTrigger("die");

        if (GetComponent<PlayerMovement>() != null)
        {
            GetComponent<PlayerMovement>().enabled = false;
            yield return new WaitForSeconds(gameOverCooldown);
            uiManager.GameOver(); // Show Game Over screen
        }

        if (GetComponent<EnemyTest>() != null)
        {
            FindFirstObjectByType<Objective>().AddKill();
            GetComponent<EnemyTest>().Deactivate();
        }

        if (GetComponent<RangedEnemy>() != null)
        {
            FindFirstObjectByType<Objective>().AddKill();
            GetComponent<RangedEnemy>().Deactivate();
        }
    }

}

