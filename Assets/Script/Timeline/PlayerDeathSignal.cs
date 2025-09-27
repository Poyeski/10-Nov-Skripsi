using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

public class PlayerDeathSignal : MonoBehaviour
{
    [Header("Timeline yang ingin dipicu saat player mati")]
    public PlayableDirector deathTimeline;

    [Header("Scene exclusion (gunakan nama scene)")]
    public string[] excludedScenes;

    public static PlayerDeathSignal Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnPlayerDeath()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        foreach (var s in excludedScenes)
        {
            if (s == currentScene)
            {
                TriggerTimeline();
                return; // stop, jangan panggil GameOver
            }
        }

        // Scene biasa → panggil GameOver
        if (GameOverController.Instance != null)
            GameOverController.Instance.TriggerGameOver();
    }

    private void TriggerTimeline()
    {
        if (deathTimeline != null)
        {
            Debug.Log("[PlayerDeathSignal] Player mati, trigger timeline untuk scene: " +
                       SceneManager.GetActiveScene().name);
            deathTimeline.Play();
        }
        else
        {
            Debug.LogWarning("[PlayerDeathSignal] DeathTimeline belum diassign!");
        }
    }
}
