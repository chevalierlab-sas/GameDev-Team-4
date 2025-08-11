using UnityEngine;

public class EnemyLand : MonoBehaviour
{
    // SerializedField biar gampang ngatur ngaturnya
    [SerializeField] private float walkSpeed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float enemyDamage;

    // Variabel untuk komponen yang dibutuhkan
    private Rigidbody2D rb;
    private BoxCollider2D playerDetection;
    private CapsuleCollider2D enemyCollider;
    private Animator anim;

    //variabel
    private float moveX;
    private float moveY;
    private bool playerDetected = false;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerDetection = GetComponentInChildren<BoxCollider2D>();
        enemyCollider = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        moveX = Input.GetAxis("Horizontal");
        moveY = Input.GetAxis("Vertical");


        if (moveX > 0.01f)
            transform.localScale = new Vector2(2.5f, 2.5f); //Player menghadap ke kanan
        else if (moveX < -0.01f)
            transform.localScale = new Vector2(-2.5f, 2.5f); //Player menghadap ke kiri

        if (onWall() && IsGrounded())
        {
            Jump();
        }

        if (playerDetected)
        {
            Jump();
            playerDetected = false;
        }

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

    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(enemyCollider.bounds.center, enemyCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            print("Hi");
            //collision.GetComponent<PlayerHealth>().TakeDamage(enemyDamage);
            playerDetected = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(enemyDamage);
        }
    }
}
