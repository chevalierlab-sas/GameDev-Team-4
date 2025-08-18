using UnityEngine;

public class TalkSequence : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [SerializeField] private string[] whosTalking; // Names of the characters speaking
    [SerializeField] private string[] dialogueLines; // Lines to display in the dialogue box
    private DialogueManager dialogueManager; // Reference to the DialogueManager
    private BoxCollider2D boxCollider; // Reference to the BoxCollider2D component

    private void Awake()
    {
        dialogueManager = FindFirstObjectByType<DialogueManager>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Talk(); // Call the Talk method to handle dialogue interaction
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Talk(); // Call the Talk method to handle dialogue interaction

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.SetActive(false); // Deactivate the TalkSequence object when player exits the trigger
            boxCollider.enabled = false; // Disable the BoxCollider2D to prevent further triggers
        }
    }

    private void Talk()
    {
        dialogueManager.StartDialogue(dialogueLines, whosTalking); // Start the dialogue with the provided lines
        boxCollider.enabled = false; // Disable the BoxCollider2D to prevent further triggers
    }
}
