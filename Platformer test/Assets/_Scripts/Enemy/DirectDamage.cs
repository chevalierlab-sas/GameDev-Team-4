using UnityEngine;

public class DirectDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private float damageAmount; // Amount of damage to apply
    [SerializeField] private float knockbackForce; // Force of the knockback effect

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Health>().TakeDamage(damageAmount);
            collision.GetComponent<PlayerMovement>().Knockback(knockbackForce, transform);
        }
        else if (collision.CompareTag("Enemy"))
            collision.GetComponent<Health>().TakeDamage(damageAmount);
    }
}
