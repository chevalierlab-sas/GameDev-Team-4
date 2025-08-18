using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxTravelDistance; // distance maksimal bullet dapat bergerak sebelum despawn
    [SerializeField] private AudioClip hitSound; // Sound to play when the projectile hits something
    [SerializeField] private float bulletDamage = 1f; // Damage dealt by the projectile

    private Vector2 direction;
    private bool hit;

    private BoxCollider2D boxCollider;
    private Animator anim;
    private Vector2 startPos;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (hit) return;

        Vector2 movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed);

        if (Vector2.Distance(startPos, transform.position) >= maxTravelDistance)
        {
            Deactivate();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            BulletHit();
            other.GetComponent<Health>().TakeDamage(bulletDamage); // Assuming the projectile deals 1 damage to enemies
        }
        else if (other.CompareTag("Ground") || other.CompareTag("Trap"))
        {
            BulletHit();
        }
        print("Projectile hit: " + other.name);

    }

    public void SetDirection(Vector2 _direction)
    {
        direction = _direction.normalized;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;
        startPos = transform.position;

        if (direction.x != 0)
        {
            float localscaleX = Mathf.Abs(transform.localScale.x) * Mathf.Sign(direction.x);
            transform.localScale = new Vector3(localscaleX, transform.localScale.y);
        }
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
        hit = false;
        boxCollider.enabled = true;
    }

    private void BulletHit()
    {
        SoundManager.Instance.PlaySound(hitSound); // Play hit sound when projectile hits something
        hit = true;
        boxCollider.enabled = false;
        anim.SetTrigger("Hit");
        Deactivate();
    }
}
