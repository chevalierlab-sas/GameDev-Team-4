using UnityEngine;
using UnityEngine.UI;

public class SelectionArrowGameOver : MonoBehaviour
{
    [SerializeField] private RectTransform[] options;
    [SerializeField] private AudioClip moveSound; // Sound to play when moving the selection arrow
    [SerializeField] private AudioClip interactSound; // Sound to play when interacting with the selected option
    private RectTransform rect;
    private int currentPos;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        currentPos = 0; // Start at the first option
        rect.position = new Vector2(rect.position.x, options[currentPos].position.y);
    }

    private void Update()
    {
        // Change position of arrow
        if (Input.GetKeyDown(KeyCode.W) || (Input.GetKeyDown(KeyCode.UpArrow)))
        {
            ChangePos(-1); // Move up in the options
        }
        else if(Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            ChangePos(1); // Move down in the options
        }

        // Interact with the selected option
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Interact(); // Trigger interaction with the selected option
        }
    }

    private void ChangePos(int change)
    {
        currentPos += change;

        if (change != 0)
            SoundManager.Instance.PlaySound(moveSound); // Play sound when moving the selection arrow

        if (currentPos < 0)
        {
            currentPos = options.Length - 1; // Loop to the last option
        }
        else if (currentPos > options.Length - 1)
            currentPos = 0; // Loop to the first option

        //ganti posisi y
        rect.position = new Vector2(rect.position.x, options[currentPos].position.y);
        print(options);  
    }

    private void Interact()
    {
        SoundManager.Instance.PlaySound(interactSound); // Play sound when interacting with the selected option

        // Implement interaction logic here, e.g., triggering a menu action or changing a setting
        options[currentPos].GetComponent<Button>().onClick.Invoke(); // Invoke the button click event of the selected option
    }
}
