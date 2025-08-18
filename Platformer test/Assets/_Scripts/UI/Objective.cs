using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Objective : MonoBehaviour
{ 
    [SerializeField] public TextMeshProUGUI enemyText;
    [SerializeField] GameObject[] enemy;
    private int totalEnemy;
    [SerializeField] private Image checkmark;
    [SerializeField] private TextMeshProUGUI portalText; // Biar text portal nya muncul

    public bool isFinished { get; private set; } = false; // Check if the objective is finished
    private int killedEnemy = 0;
    private float waitTextFade = 0f; // Timer for fading out portal text

    private void Start()
    {
        checkmark.enabled = false; // Disable checkmark at the start
        portalText.enabled = false; // Disable portal text at the start
        for (int i = 0; i < enemy.Length; i++)
        {
            if (enemy[i] != null)
            {
                totalEnemy++;
            }
        }
        UpdateEnemyText();
        if (totalEnemy >= 10) 
        {
            enemyText.rectTransform.anchoredPosition -= new Vector2(70, 0); // fix text position if totalEnemy is 10 or more
            checkmark.rectTransform.anchoredPosition -= new Vector2(70, 0); // fix checkmark position if totalEnemy is 10 or more
            
        }
    }

    private void Update()
    {
        if (isFinished)
        {
            waitTextFade += Time.deltaTime; // Increment timer for fading out portal text
            if (waitTextFade > 5f)
            {
                StartCoroutine(PortalTextFade(2)); // Start fading out portal text
            }
        }
    }

    // Panggil ini setiap kali musuh mati
    public void AddKill()
    {
        killedEnemy++;
        UpdateEnemyText();
    }

    private void UpdateEnemyText()
    {
        enemyText.text = $"{killedEnemy}/{totalEnemy}";
        if(killedEnemy >= totalEnemy)
        {
            waitTextFade = 0f; // Durasi fade out untuk portal text
            checkmark.enabled = true; // Show checkmark when all enemies are killed
            isFinished = true; // Set objective as finished when all enemies are killed
            portalText.enabled = true; // Show portal text when objective is finished

        }
    }


    private IEnumerator PortalTextFade(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            portalText.color = new Color(1,1,1, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        portalText.color = new Color(1, 1, 1, 0); // Ensure alpha is set to 0 at the end
        portalText.enabled = false; // Disable portal text after fading out
    }
}
