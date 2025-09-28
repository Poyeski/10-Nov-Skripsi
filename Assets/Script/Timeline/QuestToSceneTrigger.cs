using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestToSceneTrigger : MonoBehaviour
{
    [Header("Quest Settings")]
    public Quest targetQuestSO; // Drag & drop ScriptableObject Quest di sini

    [Header("Scene Settings")]
    public string sceneName; // Scene tujuan

    private bool hasTriggered = false; // mencegah load scene berulang

    private void Update()
    {
        if (hasTriggered || targetQuestSO == null || QuestController.Instance == null) return;

        string questID = targetQuestSO.questID;

        // Cek apakah quest sudah selesai
        if (QuestController.Instance.IsQuestCompleted(questID))
        {
            Debug.Log($"[QuestToSceneTrigger] Quest {questID} selesai → load scene {sceneName}");
            hasTriggered = true;
            SceneManager.LoadScene(sceneName);
        }
    }
}
