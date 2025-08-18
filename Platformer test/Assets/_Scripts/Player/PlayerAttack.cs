using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Component")]
    [SerializeField] private float rangedAttackCooldown;
    [SerializeField] private float meleeAttackCooldown;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject[] bullets;
    [SerializeField] private GameObject meleeHitbox; // Prefab untuk hitbox serangan melee
    [SerializeField] private float meleeDamage;

    [Header("Attack Sound")]
    [SerializeField] private AudioClip gunShot;
    [SerializeField] private AudioClip swingSound;

    private Animator anim;
    private PlayerMovement playerMovement;
    private float cooldownTimer = Mathf.Infinity;
    public bool isAttacking = false;


    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && cooldownTimer >= rangedAttackCooldown && playerMovement.CanAttack())
            RangedAttack();

        if (Input.GetMouseButtonDown(0) && cooldownTimer >= meleeAttackCooldown && playerMovement.CanAttack())
            MeleeAttack();

        cooldownTimer += Time.deltaTime;
        if (isAttacking)
        {
            if (cooldownTimer >= meleeAttackCooldown)
            {
                isAttacking = false; // Reset isAttacking setelah cooldown selesai
            }
        }
    }

    private void RangedAttack()
    {
        isAttacking = true;
        SoundManager.Instance.PlaySound(gunShot);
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

    private void MeleeAttack()
    {
        isAttacking = true;
        SoundManager.Instance.PlaySound(swingSound);
        anim.SetTrigger("Melee");
        cooldownTimer = 0f;
        meleeHitbox.transform.position = firePoint.position;
        meleeHitbox.GetComponent<AttackSlash>().Slash(Mathf.Sign(transform.localScale.x));
    }

}
