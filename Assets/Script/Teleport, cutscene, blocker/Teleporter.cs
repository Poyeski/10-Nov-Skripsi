using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public string nextScene;
    public string requiredQuest;

    public enum QuestRequirementType { None, Active, Completed }
    public QuestRequirementType questRequirement = QuestRequirementType.None;

    [Header("Teleport Settings")]
    public string targetSpawnPoint; // ID spawn point di scene tujuan

    [Header("Debug Settings")]
    public bool enableDebug = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (enableDebug) Debug.Log($"[Teleporter] Player masuk trigger {gameObject.name}"); //breakpoint

        if (CheckQuestCondition())
        {
            if (enableDebug) Debug.Log("[Teleporter] Quest OK → teleport ke " + nextScene);

            SaveController.Instance.nextSpawnPoint = targetSpawnPoint;
            SaveController.Instance.SaveGame();

            // Teleport pindah scene → tangani spawn lewat SaveController
            SaveController.Instance.PrepareTeleport(nextScene); //breakpoint
        }
        else
        {
            if (enableDebug) Debug.Log("[Teleporter] Quest belum sesuai, teleporter terkunci.");
        }
    }

    private bool CheckQuestCondition()
    {
        if (questRequirement == QuestRequirementType.None)
        {
            if (enableDebug) Debug.Log("[Teleporter] Tidak ada requirement, bebas teleport.");
            return true;
        }

        if (string.IsNullOrEmpty(requiredQuest))
        {
            Debug.LogWarning("[Teleporter] requiredQuest kosong, mengizinkan teleport.");
            return true;
        }

        switch (questRequirement)
        {
            case QuestRequirementType.Active:
                bool active = QuestController.Instance.IsQuestActive(requiredQuest);
                if (enableDebug) Debug.Log($"[Teleporter] Cek Active quest {requiredQuest} → {active}");
                return active;

            case QuestRequirementType.Completed:
                bool completed = QuestController.Instance.IsQuestCompleted(requiredQuest)
                                 || QuestController.Instance.IsQuestHandedIn(requiredQuest);
                if (enableDebug) Debug.Log($"[Teleporter] Cek Completed quest {requiredQuest} → {completed}");
                return completed;

            default:
                return false;
        }
    }
}
