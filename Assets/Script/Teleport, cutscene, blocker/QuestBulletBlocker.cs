using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class QuestBulletBlocker : MonoBehaviour
{
    public enum DisableCondition
    {
        None,
        QuestActive,
        QuestComplete,
        Both
    }

    [Header("Quest Settings")]
    public Quest questSO;
    public string requiredQuestID;
    public bool requireQuest = true;
    public DisableCondition disableCondition = DisableCondition.Both;

    [Header("Bullet Block Settings")]
    public bool destroyBullet = true;

    private void Start()
    {
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;

        if (requireQuest && QuestController.Instance != null)
        {
            if (ShouldDisableBlocker())
                gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!gameObject.activeSelf) return;

        if (requireQuest && QuestController.Instance != null)
        {
            if (ShouldDisableBlocker())
                gameObject.SetActive(false);
        }
    }

    private string GetQuestID()
    {
        return questSO != null ? questSO.questID : requiredQuestID;
    }

    private bool ShouldDisableBlocker()
    {
        string questIdToCheck = GetQuestID();
        switch (disableCondition)
        {
            case DisableCondition.None: return false;
            case DisableCondition.QuestActive: return QuestController.Instance.IsQuestActive(questIdToCheck);
            case DisableCondition.QuestComplete: return QuestController.Instance.IsQuestHandedIn(questIdToCheck);
            case DisableCondition.Both:
                return QuestController.Instance.IsQuestActive(questIdToCheck) ||
                       QuestController.Instance.IsQuestHandedIn(questIdToCheck);
        }
        return false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!gameObject.activeSelf) return;

        Bullet bullet = collision.GetComponent<Bullet>();
        if (bullet != null)
        {
            if (destroyBullet) Destroy(bullet.gameObject);
            else bullet.enabled = false;
        }
    }
}
