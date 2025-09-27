using UnityEngine;
using UnityEngine.Playables;

public class QuestCutsceneBinder : MonoBehaviour
{
    [Header("Quest yang terkait dengan cutscene ini")]
    public Quest quest;                 // 🆕 langsung drag Quest SO
    public PlayableDirector timeline;   // Timeline cutscene

    private void Reset()
    {
        if (timeline == null)
            timeline = GetComponent<PlayableDirector>();
    }
}

