using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeathSignal : MonoBehaviour
{
    [Header("Scene Settings")]
    public string badEndSceneName = "BadEnd"; // ganti sesuai nama scenemu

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

    public void TriggerDeathTimeline()
    {
        Debug.Log("[PlayerDeathSignal] Player mati → load scene Bad End");
        SceneManager.LoadScene(badEndSceneName);
    }
}
