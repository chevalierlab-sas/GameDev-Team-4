using UnityEngine;

public class AttackSlash : MonoBehaviour
{
    [SerializeField] private AudioClip slashSound; // Sound to play when the slash attack is performed
    [SerializeField] private float slashDamage = 1f; // Damage dealt by the slash attack
    

    private float direction;
    private float despawnTimer; // Time before the slash attack deactivates
    private BoxCollider2D boxCollider;
    private Animator anim;
    private Vector2 startPos;

    private Vector3 originalScale; // To store the original scale of the prefab

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        despawnTimer = 0f;

        originalScale = transform.localScale; // simpan scale asli prefab
    }
    private void Update()
    {
        despawnTimer += Time.deltaTime;
        if (despawnTimer >= 0.1f) // Adjust the time as needed for how long the slash should last
        {
            Deactivate();

        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Health>().TakeDamage(slashDamage); // Assuming the Slash deals 1 damage to enemies
        }
        print("Slash hit: " + other.name);

    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
        boxCollider.enabled = true;
    }

    public void Slash(float _direction)
    {
        despawnTimer = 0f; // Reset the timer after deactivation
        //direction = _direction;
        gameObject.SetActive(true);
        boxCollider.enabled = true;
        startPos = transform.position;

        transform.position = new Vector2(startPos.x + 0.5f * _direction, startPos.y); // Adjust the position based on direction
    }
}
