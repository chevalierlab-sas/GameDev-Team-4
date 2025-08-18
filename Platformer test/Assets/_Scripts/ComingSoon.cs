using System.Collections;
using TMPro;
using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ComingSoon : MonoBehaviour
{
    [SerializeField] GameObject scene1;
    [SerializeField] GameObject scene2;
    [SerializeField] string[] txt;
    [SerializeField] string[] who;
    private DialogueManager dialogueManager;

    private bool scene1Active = true;

    private void Awake()
    {
        dialogueManager = FindFirstObjectByType<DialogueManager>();
        scene1.SetActive(true);
        scene2.SetActive(false);
    }

    private void Update()
    {
        if (scene1Active)
        {
            dialogueManager.StartDialogue(txt, who);
            scene1Active = false;
        }

        if (Input.GetKeyUp(KeyCode.Z) && dialogueManager.index == 1) { 
            scene1.SetActive(false);
            scene2.SetActive(true);
        }

        if (dialogueManager.isDialogueActive == false) {
            SceneManager.LoadScene(0);
        }
    }
}
