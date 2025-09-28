using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class TimelineEndHandler : MonoBehaviour
{
    [Header("Timeline Settings")]
    public PlayableDirector timeline; // drag & drop PlayableDirector di Inspector

    [Header("Scene Settings")]
    public string nextSceneName; // Scene tujuan setelah timeline selesai

    private void OnEnable()
    {
        if (timeline != null)
        {
            timeline.stopped += OnTimelineStopped;
        }
    }

    private void OnDisable()
    {
        if (timeline != null)
        {
            timeline.stopped -= OnTimelineStopped;
        }
    }

    private void OnTimelineStopped(PlayableDirector director)
    {
        Debug.Log($"[TimelineEndHandler] Timeline selesai → load scene {nextSceneName}");
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
