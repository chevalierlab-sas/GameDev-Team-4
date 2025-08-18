using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health playerHealth; // Reference to the PlayerHealth script
    [SerializeField] private Image totalHealthBar;
    [SerializeField] private Image currentHealthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        totalHealthBar.fillAmount = 10; // Set the total health bar to full
    }

    // Update is called once per frame
    void Update()
    {
        currentHealthBar.fillAmount = playerHealth.currentHealth / 10;
        if (playerHealth.currentHealth <= playerHealth.startingHealth / 2)
        {
            currentHealthBar.color = new Color(1, 0, 0, 1); ; // Warna healthbar merah
        }
        else
        {
            currentHealthBar.color = new Color(0, 1, 0, 1); // Warna healthbar Hijau
        }
    }
}
