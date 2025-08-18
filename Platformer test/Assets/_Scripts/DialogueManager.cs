using System.Collections;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI dialogueName;
    [SerializeField] private float typeSpeed = 0.05f;
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private GameObject player;
    [SerializeField] private AudioClip textSound;


    private string[] lines;
    private string[] nama;
    public int index;
    public bool isTyping;
    public bool isDialogueActive = false;

    private void Awake()
    {
        dialogueBox.SetActive(false); // Initially hide the dialogue box
        dialogueText.gameObject.SetActive(false); // Initially hide the dialogue text
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            NextLine();
        }

        if (player.GetComponent<Health>().isDamaged && isDialogueActive)
        {
            ForceCloseDialogue(); // Force close dialogue if player is damaged during dialogue
        }
    }

    public void StartDialogue(string[] newLines, string[] who)
    {
        EnableAllMovement(false);
        isDialogueActive = true; // Set dialogue active state
        dialogueBox.SetActive(true); // Show the dialogue box
        dialogueName.gameObject.SetActive(true); // Show the dialogue name text
        dialogueText.gameObject.SetActive(true);
        lines = newLines;
        nama = who; // Set the names of the characters speaking
        index = 0;
        StartCoroutine(TypeLine());
    }


    private IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";
        dialogueName.text = nama[index];

        foreach (char c in lines[index].ToCharArray())
        {
            if (!isDialogueActive) yield break; // force closed
            SoundManager.Instance.PlaySound(textSound); // Play typing sound
            dialogueText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
    }

    public void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = lines[index];
            isTyping = false;
        }
        else
        {
            if (index < lines.Length - 1)
            {
                index++;
                StartCoroutine(TypeLine());
            }
            else
            {
                dialogueText.text = "";
                dialogueBox.SetActive(false); // Hide the dialogue box when finished
                dialogueText.gameObject.SetActive(false); // Hide the dialogue text
                dialogueName.gameObject.SetActive(false); // Hide the dialogue name text
                isDialogueActive = false; // Reset dialogue active state
                EnableAllMovement(true); // Enable player movement and interaction after dialogue ends
            }
        }
    }

    private void EnableAllMovement(bool status)
    {
        if (!status)
        {
            player.GetComponent<PlayerMovement>().STOP(); // STOP THE PLAYER SO THEY WON'T SLIDE ACROSS THE MAP
        }

        player.GetComponent<PlayerMovement>().enabled = status; // Disable player movement during dialogue
        player.GetComponent<PlayerAttack>().enabled = status; // Disable player attack during dialogue
        if (gameObject.GetComponent<InteractableObject>() != null)
            gameObject.GetComponent<InteractableObject>().enabled = status; // Disable interaction during dialogue

    }

    private void ForceCloseDialogue()
    {
        StopAllCoroutines();
        isTyping = false;

        index = 0;
        dialogueBox.SetActive(false);
        dialogueText.gameObject.SetActive(false);
        dialogueName.gameObject.SetActive(false); // Hide the dialogue name text
        isDialogueActive = false;
        StopAllCoroutines();
        dialogueText.text = "";
        EnableAllMovement(true);
    }
}