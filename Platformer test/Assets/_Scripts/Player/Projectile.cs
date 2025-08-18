using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxTravelDistance; // distance maksimal bullet dapat bergerak sebelum despawn
    [SerializeField] private AudioClip hitSound; // Sound to play when the projectile hits something
    [SerializeField] private float bulletDamage = 1f; // Damage dealt by the projectile

    private float direction;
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
        float movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed, 0, 0);
        if (Vector2.Distance(startPos, transform.position) >= maxTravelDistance)
        {
            Deactivate();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            BulletHit();
            other.GetComponent<Health>().TakeDamage(bulletDamage); // Assuming the projectile deals 1 damage to enemies
        }
        else if (other.CompareTag("Ground") || other.CompareTag("Trap")){
            BulletHit();
        }
        print("Projectile hit: " + other.name);

    }

    public void SetDirection(float _direction)
    {
        direction = _direction;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;
        startPos = transform.position;

        float localscaleX = transform.localScale.x;
        if (Mathf.Sign(localscaleX) != _direction)
            localscaleX = -localscaleX;

        transform.localScale = new Vector3(localscaleX, transform.localScale.y, transform.localScale.z);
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
