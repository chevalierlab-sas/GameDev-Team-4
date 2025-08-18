using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Game Over Screen")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private AudioClip gameOverAudio;

    [Header("Level Complete Screen")]
    [SerializeField] private GameObject levelCompleteScreen;
    [SerializeField] private AudioClip levelCompleteAudio;

    [Header("Pause Screen")]
    [SerializeField] private GameObject pauseScreen; // Optional: Add a pause screen if needed
    [SerializeField] private AudioClip pauseAudio; // Optional: Add a pause sound if needed

    private CanvasGroup canvasGroup;
    private CanvasGroup levelCompleteCanvasGroup;

    private void Awake()
    {
        canvasGroup = gameOverScreen.GetComponent<CanvasGroup>();
        levelCompleteCanvasGroup = levelCompleteScreen.GetComponent<CanvasGroup>();
        if (gameOverScreen != null)
            gameOverScreen.SetActive(false); // Deactivate the Game Over screen
        if (levelCompleteScreen != null)
            levelCompleteScreen.SetActive(false); // Deactivate the Level Complete screen
        if (pauseScreen != null)
            pauseScreen.SetActive(false); // Deactivate the Game Over screen
    }

    private void Update()
    {
        if (pauseScreen != null){
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (pauseScreen.activeInHierarchy) 
                    PauseGame(false); // unpause
                else
                    PauseGame(true); // Show pause screen when Escape is pressed
            }
        }
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true); // Activate the Game Over screen
        StartCoroutine(FadeIn(canvasGroup, 0.7f)); // Start fading
        SoundManager.Instance.PlaySound(gameOverAudio); // Play Game Over sound
    }

    public void Finished()
    {
        levelCompleteScreen.SetActive(true); // Activate the Winning Screen
        StartCoroutine(FadeIn(levelCompleteCanvasGroup, 0.7f)); // Start fading
        SoundManager.Instance.PlaySound(levelCompleteAudio); // Play Winning sound
        FindFirstObjectByType<PlayerMovement>().STOP(); // STOPPING THE PLAYER'S X POSITION SO THAT IT WON'T GO INTO THE VOID IN AN OPEN MAP
        FindFirstObjectByType<PlayerMovement>().enabled = false; // Disable player movement when level is complete
        FindFirstObjectByType<PlayerAttack>().enabled = false; // Disable player respawn when level is complete

    }

    public void PauseGame(bool status)
    {
        pauseScreen.SetActive(status); // Show or hide the pause screen based on status
        
        Time.timeScale = status ? 0f : 1f; // Pause or unpause the game
        if(status)
            FindFirstObjectByType<PlayerAttack>().enabled = false; // Disable player respawn when level is complete
        else
            FindFirstObjectByType<PlayerAttack>().enabled = true; // Enable player respawn when unpaused
    }

    #region UI Button Methods
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload the current scene
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0); // Go to main menu
    }

    public void Quit()
    {
        Application.Quit(); // Quit the application
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Stop playing in the editor when quitting (will only execute in the editor)
        #endif
    }

    public void NextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex); // Load the next level
        }
        else
        {
            MainMenu(); // If no next level, go to main menu
        }
    }

    public void SoundVolume()
    {
        SoundManager.Instance.ChangeSoundVolume(0.1f); // Increase sound volume by 0.1
    }
    public void MusicVolume()
    {
        SoundManager.Instance.ChangeMusicVolume(0.1f); // Increase music volume by 0.1
    }
    #endregion

    private IEnumerator FadeIn(CanvasGroup group, float duration)
    {
        group.alpha = 0f; // Start with alpha at 0
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            group.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
        group.alpha = 1f; // Ensure alpha is set to 1 at the end
    }


}
