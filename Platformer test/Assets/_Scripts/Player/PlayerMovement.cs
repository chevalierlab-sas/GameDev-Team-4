using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // SerializedField biar gampang ngatur ngaturnya
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    [SerializeField] private float jumpPower;
    [SerializeField] private float dashPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    // Variabel untuk komponen yang dibutuhkan
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private Animator anim;
    private PlayerHealth playerHealth;

    // variabel moveset
    private float maxJumpCount = 1; // jumlah lompatan maksimum (gatau kenapa kalau 2 malah jadi triple jump)
    private float jumpCount = 0; // jumlah lompatan yang sudah dilakukan
    private float wallJumpCooldown;

    private float dashCooldown;
    private float dashTime = 0.2f; // waktu dash
    private float dashCooldownDuration = 1f; // cooldown setelah dash
    private float nextDashTime = 0f; // waktu berikutnya bisa dash
    private bool isDashing;
    private bool airDash;

    private bool isKnockedBack;
    private float knockbackDuration;
    private float knockbackTimer;

    //variabel untuk input movement
    private float moveX;
    private float moveY;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if ( playerHealth.currentHealth > 0)
        {
            if (isKnockedBack)
            {
                if (IsGrounded())
                {
                    knockbackTimer -= Time.deltaTime;
                    if (knockbackTimer <= 0f)
                        isKnockedBack = false;
                }

                dashCooldown = dashTime;
                isDashing = false; // Reset dashing state when knocked back
                return; // skip movement logic
            }

            moveX = Input.GetAxis("Horizontal");
            moveY = Input.GetAxis("Vertical");


            if (moveX > 0.01f)
                transform.localScale = new Vector2(2f, 2f); //Player menghadap ke kanan
            else if (moveX < -0.01f)
                transform.localScale = new Vector2(-2f, 2f); //Player menghadap ke kiri

            //DASHING MOVE
            if (isDashing)
            {
                dashCooldown -= Time.deltaTime;
                float direction = Mathf.Sign(transform.localScale.x);
                rb.linearVelocity = new Vector2(direction * dashPower, 0);

                if (dashCooldown <= 0)
                {
                    isDashing = false;
                }

                return;
            }

            //wall jump logic
            if (wallJumpCooldown > 0.2f) // bisa melakukan wall jump kalau wall jump cooldown nya sudah lebih dari 0.2 detik
            {


                rb.linearVelocity = new Vector2(moveX * walkSpeed, rb.linearVelocity.y);

                if (onWall() && !IsGrounded())
                {
                    rb.gravityScale = 5; //player tidak diam di pos Y wall
                    rb.linearVelocity = Vector2.zero;
                }
                else
                    rb.gravityScale = 1;

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    Jump();
                    rb.gravityScale = 1; // biar bisa lompat ke atas setelah wall jump
                }

                //Dash mechanic
                if (Input.GetKeyDown(KeyCode.LeftShift) && Time.time >= nextDashTime)
                {
                    if (IsGrounded() || !airDash) // bisa dash kalau di tanah atau sudah melakukan air dash
                    {
                        dash();
                        nextDashTime = Time.time + dashCooldownDuration; // set waktu berikutnya bisa dash
                        airDash = true; // set air dash true supaya tidak bisa dash lagi di udara

                        if (!IsGrounded())
                        {
                            airDash = true; // Set air dash true jika player melakukan dash di udara
                        }
                    }
                }

            }
            else
                wallJumpCooldown += Time.deltaTime; //walljump cooldown akan bertambah jika tidak melakukan wall jump

            // Air Dash
            if (IsGrounded())
            {
                jumpCount = 0; // Reset jump count ketika di tanah
                airDash = false; // Reset air dash ketika di tanah
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero; // Stop player movement when dead
        }

        
    }

    private void Jump()
    {
        if (IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
        }
        else if (onWall() && !IsGrounded())
        {
            wallJumpCooldown = 0;
            rb.linearVelocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 3 / 4, 6);
        }
        else if (jumpCount < maxJumpCount)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpCount++;
        }
    }


    private bool IsGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }

    private void dash()
    {
        isDashing = true;
        dashCooldown = dashTime;

        float direction = Mathf.Sign(transform.localScale.x); // Mendapatkan arah dash berdasarkan skala player
        rb.linearVelocity = new Vector2(direction * dashPower, 0); //idk if this'll work
    }

    public bool canAttack()
    {
        return !isDashing && wallJumpCooldown > 0.2f && !onWall();
    }

    public void knockback(float knockbackPower, Transform attacker)
    {
        if (playerHealth.isDamaged)
        {
            return; // tidak bisa knockback selama invulnerable
        }
        Vector2 direction = (transform.position - attacker.position).normalized;
        direction.y = 3.5f;

        rb.linearVelocity = new Vector2(direction.x * knockbackPower, direction.y);

        isKnockedBack = true;
        //if(!IsGrounded())
            knockbackTimer = 0.1f; // durasi knockback
    }
}
