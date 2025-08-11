using UnityEngine;

public class ObstacleSaw : MonoBehaviour
{
    [SerializeField] private float moveDistance;
    [SerializeField] private float knockbackForce;
    [SerializeField] private float speed;
    [SerializeField] private float damage;

    private Vector2 startPos;
    private float timeOffset;

    private void Awake()
    {
        startPos = transform.position;
        timeOffset = Time.time;
    }

    private void Update()
    {
        float sine = Mathf.Sin((Time.time - timeOffset) * speed);
        float XOffset = sine * moveDistance;
        transform.position = new Vector2(startPos.x + XOffset, transform.position.y);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>().TakeDamage(damage);
            collision.GetComponent<PlayerMovement>().knockback(knockbackForce, transform); // Set isDamaged to true when taking damage
        }
    }
}