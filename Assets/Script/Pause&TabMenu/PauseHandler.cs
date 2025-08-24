using UnityEngine;

public class PauseHandler : MonoBehaviour
{
    [Header("Audio Settings")]
    public bool pauseAudioEffects = true; // hentikan SFX
    public bool pauseBGM = false;         // BGM tetap jalan jika false

    private AudioSource[] allAudio;

    void Start()
    {
        allAudio = FindObjectsOfType<AudioSource>();
    }

    void Update()
    {
        if (!pauseAudioEffects) return;

        foreach (var a in allAudio)
        {
            if (!pauseBGM && a.gameObject.CompareTag("BGM")) continue;

            if (PauseController.IsGamePaused)
            {
                if (a.isPlaying) a.Pause();
            }
            else
            {
                if (!a.isPlaying) a.UnPause();
            }
        }
    }
}
