using UnityEngine;
using UnityEngine.Rendering;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    private AudioSource audioSource;
    private AudioSource soundSource;
    private AudioSource musicSource;
    private bool isMax = false; // Flag to check if the volume is at maximum


    private void Awake()
    {
        soundSource = GetComponent<AudioSource>();
        musicSource = transform.GetChild(0).GetComponent<AudioSource>();
        audioSource = GetComponent<AudioSource>();

        // keep this object even when changing scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != null && Instance != this)
            Destroy(gameObject); // Destroy duplicate instances

        ChangeMusicVolume(0); // Initialize music volume
        ChangeSoundVolume(0); // Initialize sound volume
    }

    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void LoopSong(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void StopSound()
    {
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;
    }

    public void ChangeSoundVolume(float _change)
    {
        ChangeSourceVolume(1, "soundVolume", _change, soundSource);
    }
    public void ChangeMusicVolume(float _change)
    {
        ChangeSourceVolume(0.3f, "musicVolume", _change, musicSource);
    }

    private void ChangeSourceVolume(float baseVolume, string volumeName, float change, AudioSource source)
    {
        float currentVolume = PlayerPrefs.GetFloat(volumeName, 1); //load the current volume from PlayerPrefs
        currentVolume += change;

        if (currentVolume > 1f && !isMax)
        {
            currentVolume = 1;
            isMax = true; // Set isMax to true if volume reaches maximum
        }
        else if (isMax)
        {
            currentVolume = 0;
            isMax = false; // Reset isMax if volume goes below maximum
        }

        float finalVolume = baseVolume * currentVolume; // Calculate final volume based on base volume and current volume
        source.volume = finalVolume;

        PlayerPrefs.SetFloat(volumeName, currentVolume); // Save the new volume to PlayerPrefs
    }
}
