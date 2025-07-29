using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour
{
    [SerializeField] private float knockbackForce; // Gaya knockback yang diberikan ke pemain
    [SerializeField] private int enemyDamage; // Damage yang diberikan ke pemain
    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("hi");
        if (collision.CompareTag("Player"))
        {
            // Misalnya, jika musuh menyentuh pemain, lakukan sesuatu
            collision.GetComponent<PlayerHealth>().TakeDamage(enemyDamage); // Contoh damage, ganti dengan logika damage yang sesuai
            collision.GetComponent<PlayerMovement>().knockback(knockbackForce, transform); // Set isDamaged to true when taking damage
        }
    }
}
