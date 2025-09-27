using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayableDirector))]
public class TimelineSceneSwitcher : MonoBehaviour
{
    [Tooltip("Nama scene tujuan setelah timeline selesai")]
    public string targetScene;

    private PlayableDirector director;

    private void Awake()
    {
        director = GetComponent<PlayableDirector>();
        director.stopped += OnTimelineStopped;
    }

    private void OnDestroy()
    {
        if (director != null)
            director.stopped -= OnTimelineStopped;
    }

    private void OnTimelineStopped(PlayableDirector d)
    {
        if (!string.IsNullOrEmpty(targetScene))
        {
            Debug.Log("[TimelineSceneSwitcher] Timeline selesai, pindah scene → " + targetScene);
            SceneManager.LoadScene(targetScene);
        }
    }
}
