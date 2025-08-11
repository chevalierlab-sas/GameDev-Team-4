using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] bullets;
    
    private Animator anim;
    private PlayerMovement playerMovement;
    private float cooldownTimer = Mathf.Infinity;
    

    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && cooldownTimer >= attackCooldown && playerMovement.canAttack())
            RangedAttack();

        cooldownTimer += Time.deltaTime;
    }

    private void RangedAttack()
    {
        anim.SetTrigger("Ranged");
        cooldownTimer = 0f;
        for (int i = 0; i < bullets.Length; i++)
        {
            if (!bullets[i].activeInHierarchy)
            {
                bullets[i].transform.position = firePoint.position;
                bullets[i].GetComponent<Projectile>().SetDirection(Mathf.Sign(transform.localScale.x));
                break; // keluar dari loop setelah nemu 1 bullet
            }
        }
    }
}
