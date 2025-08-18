using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    [Header("Enemy Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float attackCooldown;
    [SerializeField] private float chaseRange;

    [Header("Enemy Stats")]
    [SerializeField] private float attackHitbox;
    [SerializeField] private float collision;
    [SerializeField] private float jumpPower;
    [SerializeField] private float knockbackForce;
    [SerializeField] private float enemyDamage;

    [Header("Other Object Needed")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] bullets;
    [SerializeField] private Transform firePoint;

    private Rigidbody2D rb;
    private BoxCollider2D enemyCollider;
    private Health playerHealth;
    private PlayerMovement playerMovement;
    private float cooldownTimer = Mathf.Infinity;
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
        if (distance < chaseRange && distance > attackHitbox)
        {
            // Ngejer player kalau player ada di chase range
            anim.SetBool("Moving", true); // Set animasi berjalan
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
            if (direction.x > 0.01f)
                transform.localScale = new Vector2(-1f, 1f); //enemy menghadap ke kanan
            else if (direction.x < -0.01f)
                transform.localScale = new Vector2(1f, 1f); //enemy menghadap ke kiri

        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);// stop movement if player is out of chase range
            anim.SetBool("Moving", false); // Set animasi berjalan
        }

        if (distance < collision)
        {
            // Melakukan serangan jika pemain berada dalam jarak serangan
            playerHealth.TakeDamage(enemyDamage);
            playerMovement.Knockback(knockbackForce, transform);
        }
        if (distance < attackHitbox && cooldownTimer >= attackCooldown)
        {
            // nembak bullet ke arah player
            cooldownTimer = 0f;
            RangedAttack();
        }

        cooldownTimer += Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        // Menampilkan gizmos untuk chase range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distance);

        // Menampilkan gizmos untuk attack hitbox
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackHitbox);
        Gizmos.DrawWireSphere(transform.position, collision);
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

    private void RangedAttack()
    {
        cooldownTimer = 0f;
        Vector2 directionToPlayer = (player.position - firePoint.position).normalized;

        for (int i = 0; i < bullets.Length; i++)
        {
            if (!bullets[i].activeInHierarchy)
            {
                bullets[i].transform.position = firePoint.position;
                bullets[i].GetComponent<EnemyProjectile>().SetDirection(directionToPlayer);
                break; // keluar dari loop setelah nemu 1 bullet
            }
        }
    }
}
