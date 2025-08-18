using UnityEngine;

public class EnemyTest : MonoBehaviour
{
    [Header("Enemy Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float chaseRange;
    [SerializeField] private float attackHitbox;

    [Header("Enemy Stats")]
    [SerializeField] private float jumpPower;
    [SerializeField] private float knockbackForce;
    [SerializeField] private float enemyDamage;

    [Header("Other Object Needed")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform player;

    private float chaseCooldown = 0f; // Cooldown untuk ngejar player

    private Rigidbody2D rb;
    private BoxCollider2D enemyCollider;
    private Health playerHealth;
    private PlayerMovement playerMovement;
    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<BoxCollider2D>();
        playerHealth = player.GetComponent<Health>();
        playerMovement = player.GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        float distance = Vector2.Distance(transform.position, player.position); // Menghitung jarak antara musuh dan pemain
        if (distance < chaseRange)
        {
            chaseCooldown += Time.deltaTime; // Increment chase cooldown
            if (chaseCooldown < 1f) // Jika cooldown belum cukup, tidak melakukan chase
                return;

            // Ngejer player kalau player ada di chase range
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x *moveSpeed, rb.linearVelocity.y);
            if (direction.x > 0.01f)
                transform.localScale = new Vector2(-1f, 1f); //enemy menghadap ke kanan
            else if (direction.x < -0.01f)
                transform.localScale = new Vector2(1f, 1f); //enemy menghadap ke kiri
            anim.SetBool("Moving", true); // Set animasi berjalan
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // stop movement if player is out of chase range
            anim.SetBool("Moving", false); // Set animasi berjalan
        }

        if (distance < attackHitbox)
        {
            // Melakukan serangan jika pemain berada dalam jarak serangan
            playerHealth.TakeDamage(enemyDamage);
            playerMovement.Knockback(knockbackForce, transform);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("Moving", false); // Set animasi berjalan
            chaseCooldown = 0f;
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

    public void Deactivate()
    {
        gameObject.SetActive(false);
        enemyCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyJump") && IsGrounded())
        {
            Jump();
        }
    }
}
