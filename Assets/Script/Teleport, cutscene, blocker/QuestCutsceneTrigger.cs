using UnityEngine;
using UnityEngine.Playables;

public class QuestCutsceneTrigger : MonoBehaviour
{
    public static QuestCutsceneTrigger Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Play cutscene timeline untuk quest tertentu
    /// </summary>
    public void PlayCutscene(Quest quest)
    {
        if (quest == null)
        {
            Debug.LogWarning("[QuestCutsceneTrigger] Quest null, tidak bisa mainkan cutscene");
            return;
        }

        QuestCutsceneBinder[] binders = FindObjectsOfType<QuestCutsceneBinder>();
        foreach (var binder in binders)
        {
            if (binder.quest == quest && binder.timeline != null) // 🆕 langsung bandingkan Quest
            {
                Debug.Log($"[QuestCutsceneTrigger] Play cutscene untuk quest {quest.questID}");
                binder.timeline.Play();
                return;
            }
        }

        Debug.LogWarning($"[QuestCutsceneTrigger] Tidak ada cutscene binder ditemukan untuk quest {quest.questID}");
    }
}
