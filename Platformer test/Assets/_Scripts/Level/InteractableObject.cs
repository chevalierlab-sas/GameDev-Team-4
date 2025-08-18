using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] private GameObject button;

    [Header("Dialogue Settings")]
    [SerializeField] private string[] whosTalking; // Names of the characters speaking
    [SerializeField] private string[] dialogueLines; // Lines to display in the dialogue box

    private DialogueManager dialogueManager; // Reference to the DialogueManager
    private bool isPlayerInRange = false;
    private SpriteRenderer buttonImage; // Reference to the button's SpriteRenderer
    private Vector2 originalButtonPosition; // i'm the original                                button position, and these codes are pissing me off

    private void Awake()
    {
        button.SetActive(true); // Initially hide the button
        buttonImage = button.GetComponent<SpriteRenderer>(); // Get the SpriteRenderer component of the button
        buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, 0f); // Set initial alpha to 0
        originalButtonPosition = button.transform.position; // Store the original position of the button
        dialogueManager = FindFirstObjectByType<DialogueManager>(); // Find the DialogueManager in the scene
    }

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.F) && dialogueManager.isDialogueActive == false)
            dialogueManager.StartDialogue(dialogueLines, whosTalking); // Start the dialogue with the provided lines
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(ButtonPopUp(0.2f, 0.5f)); // Fade in the button over 0.5 seconds

        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            isPlayerInRange = true; // Set flag when player is in range
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(ButtonPopDown(0.2f, 0.5f)); // Fade out the button over 0.5 seconds
            isPlayerInRange = false; // Reset flag when player exits range
        }
    }

    private IEnumerator ButtonPopUp(float duration, float distance)
    {
        Vector2 startPosition = originalButtonPosition;
        Vector2 targetPosition = startPosition + new Vector2(0, distance);

        buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, 0f); // Reset alpha to 0
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            button.transform.position = Vector2.Lerp(startPosition, targetPosition, elapsed / duration);

            buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, 1);
    }

    private IEnumerator ButtonPopDown(float duration, float distance)
    {
        Vector2 startPosition = button.transform.position;
        Vector2 targetPosition = startPosition - new Vector2(0, distance);

        buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, 1f); // Reset alpha to 1
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            button.transform.position = Vector2.Lerp(startPosition, targetPosition, elapsed / duration);

            buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        buttonImage.color = new Color(buttonImage.color.r, buttonImage.color.g, buttonImage.color.b, 0);
    }
}
