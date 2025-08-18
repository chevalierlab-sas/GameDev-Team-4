using System.Collections;
using UnityEngine;

public class HealthCollectable : MonoBehaviour
{
    [SerializeField]private float healAmount;

    private SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer component
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    [SerializeField] private AudioClip collectableSound; // Sound to play when collected

    private bool isCollected = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.heal(healAmount);
                Deactivate();
            }
        }
    }

    private void Deactivate()
    {
        StartCoroutine(FallAndFade(0.7f)); //fade out selama 0.5 seconds
    }

    private IEnumerator FallAndFade(float duration)
    {
        if (!isCollected)
        {
            isCollected = true; // Prevent multiple collections
            SoundManager.Instance.PlaySound(collectableSound); // Play collectable sound
            rb.gravityScale = 2f; // Enable gravity to make the collectable fall
            float Xrandom = Random.Range(-0.5f, 0.5f);
            rb.linearVelocity = new Vector2(Xrandom, 5f); // Collectable keatas sebelum jatuh
            rb.constraints = RigidbodyConstraints2D.None; // Prevent rotation during fall
            rb.freezeRotation = true; // Allow rotation if needed

            float elapsed = 0f;
            Color startColor = spriteRenderer.color;

            while (elapsed < duration)
            {
                float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                elapsed += Time.deltaTime;
                yield return null;
            }

            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
            gameObject.SetActive(false);
        }
    }
}
