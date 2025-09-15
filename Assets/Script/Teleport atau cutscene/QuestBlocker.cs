using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class QuestBlocker : MonoBehaviour
{
    [Tooltip("Quest ID yang dibutuhkan untuk membuka blocker ini")]
    public string requiredQuestID;

    private void Start()
    {
        // Cek saat start, kalau quest sudah ada atau sudah complete, langsung matikan blocker
        if (QuestController.Instance != null && QuestController.Instance.IsQuestActive(requiredQuestID))
        {
            gameObject.SetActive(false);
        }
        else if (QuestController.Instance != null && QuestController.Instance.IsQuestHandedIn(requiredQuestID))
        {
            gameObject.SetActive(false);
        }

        // Daftarkan listener ke event accept quest
        QuestEvents.OnNPCTalked += OnQuestAcceptedCheck;
    }

    private void OnDestroy()
    {
        QuestEvents.OnNPCTalked -= OnQuestAcceptedCheck;
    }

    private void OnQuestAcceptedCheck(string npcID)
    {
        if (QuestController.Instance != null && QuestController.Instance.IsQuestActive(requiredQuestID))
        {
            gameObject.SetActive(false);
        }
    }
}
