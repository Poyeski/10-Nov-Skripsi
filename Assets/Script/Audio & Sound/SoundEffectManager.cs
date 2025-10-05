using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using System.Collections.Generic;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager instance;

    private static AudioSource audioSource;
    private static AudioSource randomPitchAudioSource;
    private static AudioSource voiceAudioSource;
    private static SoundEffectLibrary soundEffectLibrary;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            AudioSource[] audioSources = GetComponents<AudioSource>();

            // Ensure we have at least three AudioSources: one for normal sounds, one for random pitch sounds, and one for voice sounds
            audioSource = audioSources[0];
            randomPitchAudioSource = audioSources[1];// Assuming the second AudioSource is for random pitch sounds
            voiceAudioSource = audioSources[2];
            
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

    public static void PlayVoice(AudioClip audioClip, float pitch = 1.0f)
    {
        voiceAudioSource.pitch = pitch; // Set the pitch for the voice audio source
        voiceAudioSource.PlayOneShot(audioClip); // Play the voice audio clip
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
        randomPitchAudioSource.volume = volume; // Set the volume of the random pitch AudioSource
        voiceAudioSource.volume = volume;
    }

    public void OnValueChanged()
    {
        SetVolume(instance.sfxSlider.value); // Update the volume based on the slider value
    }
}
