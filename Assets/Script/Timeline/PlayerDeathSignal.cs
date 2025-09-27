using UnityEngine;
using UnityEngine.Playables;

public class PlayerDeathSignal : MonoBehaviour
{
    public PlayableDirector deathTimeline;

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
        if (deathTimeline != null)
        {
            Debug.Log("[PlayerDeathSignal] Trigger timeline cutscene untuk scene: " +
                       UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            deathTimeline.Play();
        }
        else
        {
            Debug.LogWarning("[PlayerDeathSignal] DeathTimeline belum diassign!");
        }
    }
}
