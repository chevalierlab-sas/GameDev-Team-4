using UnityEngine;

public class EnemyTest : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float chaseRange;
    [SerializeField] private float attackHitbox;
    [SerializeField] private float jumpPower;
    [SerializeField] private float knockbackForce;
    [SerializeField] private float enemyDamage;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform player;

    private Rigidbody2D rb;
    private CapsuleCollider2D enemyCollider;
    private PlayerHealth playerHealth;
    private PlayerMovement playerMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<CapsuleCollider2D>();
        playerHealth = player.GetComponent<PlayerHealth>();
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position); // Menghitung jarak antara musuh dan pemain
        if (distance < chaseRange)
        {
            // Ngejer player kalau player ada di chase range
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x *moveSpeed, rb.linearVelocity.y);
            if (direction.x > 0.01f)
                transform.localScale = new Vector2(-2.5f, 2.5f); //enemy menghadap ke kanan
            else if (direction.x < -0.01f)
                transform.localScale = new Vector2(2.5f, 2.5f); //enemy menghadap ke kiri
        }
        else
        {
            // Enemy bakal diem kalau player gk ada di chase range
            rb.linearVelocity = Vector2.zero;
        }

        if (distance < attackHitbox)
        {
            // Melakukan serangan jika pemain berada dalam jarak serangan
            playerHealth.TakeDamage(enemyDamage);
            playerMovement.knockback(knockbackForce, transform);
        }



    }

    private void OnDrawGizmosSelected()
    {
        // Menampilkan gizmos untuk chase range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        // Menampilkan gizmos untuk attack hitbox
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackHitbox);
    }

    private void Jump()
    {
        if (IsGrounded())
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
    }


    private bool IsGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(enemyCollider.bounds.center, enemyCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }
}
