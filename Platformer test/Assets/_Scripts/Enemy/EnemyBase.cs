using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float enemyDamage;
    protected Rigidbody2D rb;
    protected Animator anim;
    private LayerMask amogus;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void playerDetected()
    {
        onPlayerDetected();
    }

    protected virtual void onPlayerDetected()
    {

    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {

        if (((1 << collision.gameObject.layer) & amogus) != 0)
        {
            collision.GetComponent<PlayerHealth>()?.TakeDamage(enemyDamage);
        }
    }
}
