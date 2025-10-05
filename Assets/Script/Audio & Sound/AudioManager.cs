using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;   // OST
    [SerializeField] private AudioSource sfxSource;     // SFX umum
    [SerializeField] private AudioSource voiceSource;   // Voice/NPC Dialogue

    [Header("Sliders (UI Settings)")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Scene OST Settings")]
    [Tooltip("Drag OST per scene (SceneName, OST Clip)")]
    [SerializeField] private List<SceneMusic> sceneMusicList = new List<SceneMusic>();
    private Dictionary<string, AudioClip> sceneMusicDict = new Dictionary<string, AudioClip>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            foreach (var sm in sceneMusicList)
            {
                if (!sceneMusicDict.ContainsKey(sm.sceneName))
                    sceneMusicDict.Add(sm.sceneName, sm.musicClip);
            }

            SceneManager.sceneLoaded += OnSceneLoaded;

            if (musicSlider != null)
                musicSlider.onValueChanged.AddListener(SetMusicVolume);
            if (sfxSlider != null)
                sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // 🔹 Fungsi tambahan untuk stop musik lama
    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
            musicSource.clip = null;
        }
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 🔹 Stop musik lama dulu sebelum play musik scene baru
        StopMusic();
        PlaySceneMusic(scene.name);
       
    }

    public void PlaySceneMusic(string sceneName)
    {
        if (sceneMusicDict.TryGetValue(sceneName, out AudioClip clip))
        {
            if (musicSource.clip == clip) return; // sudah play musik ini
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip, float pitch = 1f)
    {
        if (clip == null) return;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayVoice(AudioClip clip, float pitch = 1f)
    {
        if (clip == null) return;
        voiceSource.pitch = pitch;
        voiceSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float value)
    {
        musicSource.volume = value;
    }

    public void SetSFXVolume(float value)
    {
        sfxSource.volume = value;
        voiceSource.volume = value;
    }
}

[System.Serializable]
public class SceneMusic
{
    public string sceneName;
    public AudioClip musicClip;
}
