using UnityEngine;
using UnityEngine.UI;

public class AudioManager_MainMenu : MonoBehaviour
{
    public static AudioManager_MainMenu Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Menu Music")]
    [SerializeField] private AudioClip menuMusic; // 👈 drag & drop musik menu di Inspector

    [Header("UI Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // main menu music
        if (menuMusic != null && musicSource != null)
        {
            musicSource.clip = menuMusic;
            musicSource.loop = true;
            musicSource.Play();
        }

        // Ambil volume yang tersimpan (default 0.5f)
        float musicVolume = PlayerPrefs.GetFloat("MenuMusicVolume", 0.5f);
        float sfxVolume = PlayerPrefs.GetFloat("MenuSFXVolume", 0.5f);

        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;

        // Hubungkan slider dengan fungsi volume
        if (musicSlider != null)
        {
            musicSlider.value = musicVolume;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfxVolume;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float value)
    {
        musicSource.volume = value;
        PlayerPrefs.SetFloat("MenuMusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        sfxSource.volume = value;
        PlayerPrefs.SetFloat("MenuSFXVolume", value);
    }

    public void StopAllMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
            musicSource.Stop();
        if (sfxSource != null && sfxSource.isPlaying)
            sfxSource.Stop();
    }
}
