using UnityEngine;

public class QuestAutoStarter : MonoBehaviour
{
    [Header("Quest Auto Start Settings")]
    public Quest[] questsToStart; // daftar quest yang otomatis aktif

    private void Start()
    {
        if (questsToStart == null || questsToStart.Length == 0) return;

        foreach (Quest quest in questsToStart)
        {
            if (quest == null) continue;
            if (!QuestController.Instance.IsQuestActive(quest.questID) &&
                !QuestController.Instance.IsQuestCompleted(quest.questID) &&
                !QuestController.Instance.IsQuestHandedIn(quest.questID))
            {
                QuestController.Instance.AcceptQuest(quest);
                Debug.Log($"[QuestAutoStarter] Auto-start quest: {quest.questName}");
            }
        }
    }
}
