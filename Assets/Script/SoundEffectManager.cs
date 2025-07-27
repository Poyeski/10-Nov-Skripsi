using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager instance;

    private static AudioSource audioSource;
    private static AudioSource randomPitchAudioSource;
    private static SoundEffectLibrary soundEffectLibrary;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            AudioSource[] audioSources = GetComponents<AudioSource>();
            audioSource = audioSources[0];
            randomPitchAudioSource = audioSources[1]; // Assuming the second AudioSource is for random pitch sounds
            soundEffectLibrary = GetComponent<SoundEffectLibrary>(); // Find the SoundEffectLibrary in the scene
            DontDestroyOnLoad(gameObject); // Keep this object across scenes
        }
        else
        {
            Destroy(gameObject); // Ensure only one instance exists
        }
    }
    // Play a sound effect by name, optionally with random pitch variation
    public static void Play(string soundName, bool randomPitch = false)
    {
        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);//    Get a random audio clip from the library
        if (audioClip != null)
        {
            // Check if random pitch is enabled
            if (randomPitch)
            {
                randomPitchAudioSource.pitch = Random.Range(1f, 1.5f); // Set a random pitch between 0.8 and 1.2
                randomPitchAudioSource.PlayOneShot(audioClip); // Play the audio clip using the random pitch AudioSource
            }
            else 
            {
            audioSource.PlayOneShot(audioClip); // Play the audio clip using the AudioSource component
            }
        }
        else
        {
            Debug.LogWarning($"Sound effect '{soundName}' not found in library.");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfxSlider.onValueChanged.AddListener(delegate { OnValueChanged(); }); // Add listener to the slider to update volume when changed
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void SetVolume(float volume)
    {
        audioSource.volume = volume; // Set the volume of the AudioSource
        randomPitchAudioSource.volume = volume;
    }

    public void OnValueChanged()
    {
        SetVolume(instance.sfxSlider.value); // Update the volume based on the slider value
    }
}
