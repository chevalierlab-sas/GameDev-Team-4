using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject playSection;
    [SerializeField] GameObject KeybindSection;

    private void Awake()
    {
        // Ensure all sections are set to inactive at the start
        mainMenu.SetActive(true);
        playSection.SetActive(false);
        KeybindSection.SetActive(false);
    }

    private void Update()
    {
        if (playSection.activeInHierarchy || KeybindSection.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                BackToMainMenu();
            }
        }
    }

    public void Play()
    {
        mainMenu.SetActive(false);
        playSection.SetActive(true);
        KeybindSection.SetActive(false);
    }

    public void Keybinds()
    {
        mainMenu.SetActive(false);
        playSection.SetActive(false);
        KeybindSection.SetActive(true);
    }

    private void BackToMainMenu()
    {
        mainMenu.SetActive(true);
        playSection.SetActive(false);
        KeybindSection.SetActive(false);
    }

    public void PLAYMYLEVEL(int levelIndex)
    {
        // Load the level with the given index
        UnityEngine.SceneManagement.SceneManager.LoadScene(levelIndex);
    }
}
