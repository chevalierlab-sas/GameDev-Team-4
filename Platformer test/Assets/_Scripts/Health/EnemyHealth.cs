using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }
    public bool isDamaged { get; private set; }
    private Animator anim;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        isDamaged = false;
    }

    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            isDamaged = true; // Set isDamaged to true when taking damage
            print(currentHealth + " current health left");
        }
        else
        {
            anim.SetTrigger("die");
        }

    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            heal(10); // Example damage value, replace with actual damage logic
        }

        if (isDamaged)
            isDamaged = false; // Reset isDamaged after handling damage

    }

    public void heal(float healAmount)
    {
        if (currentHealth > 0)
        {
            currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, startingHealth);
            anim.SetTrigger("heal");
        }
    }
}
