using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    public Transform questListContent;
    public GameObject questEntryPrefab;
    public GameObject objectiveTextPrefab;

    void Start()
    {
        UpdateQuestUI();
    }

    public void UpdateQuestUI()
    {
        foreach (Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

        // 🟢 Quest Aktif
        foreach (var quest in QuestController.Instance.activateQuests)
        {
            CreateQuestEntry(quest, Color.white, "", showProgress: true);
        }

        // 🔴 Quest Cancelled/Bypassed (versi lama tetap ada)
        foreach (var quest in QuestController.Instance.cancelledQuests)
        {
            string statusLabel = "";
            Color statusColor = Color.gray;

            // 🆕 Kalau cancelType di Quest ada, pakai untuk label
            switch (quest.quest.cancelType)
            {
                case CancelType.Cancelled:
                    statusLabel = "<color=red>(Cancelled)</color>";
                    break;
                case CancelType.Bypassed:
                    statusLabel = "<color=orange>(Bypassed)</color>";
                    break;
                default:
                    // fallback lama
                    statusLabel = quest.quest.cancelType == CancelType.Cancelled ? "(Cancelled)" : "(Bypassed)";
                    break;
            }

            CreateQuestEntry(quest, statusColor, statusLabel, showProgress: false);
        }

        if (QuestController.Instance.activateQuests.Count == 0 && QuestController.Instance.cancelledQuests.Count == 0)
        {
            QuestDescriptionUI.Instance?.Clear();
        }
    }


    private void CreateQuestEntry(QuestProgress quest, Color textColor, string statusLabel, bool showProgress)
    {
        GameObject entry = Instantiate(questEntryPrefab, questListContent);
        TMP_Text questNameText = entry.transform.Find("QuestNameText").GetComponent<TMP_Text>();
        Transform objectivesList = entry.transform.Find("ObjectiveList").transform;

        //questNameText.text = quest.quest.questName + " " + statusLabel;

        questNameText.text = $"{quest.quest.questName} {statusLabel}";
        questNameText.richText = true; // biar <color> berfungsi

        questNameText.color = textColor;

        foreach (var objective in quest.objectives)
        {
            GameObject objTextGO = Instantiate(objectiveTextPrefab, objectivesList);
            TMP_Text objText = objTextGO.GetComponentInChildren<TMP_Text>();

            if (showProgress)
            {
                objText.text = $"{objective.description} ({objective.currentAmount} / {objective.requiredAmount})";
            }
            else
            {
                objText.text = objective.description; // tanpa progress
            }
        }

        Button entryButton = entry.GetComponent<Button>();
        if (entryButton == null)
            entryButton = entry.AddComponent<Button>();

        Quest questData = quest.quest;
        entryButton.onClick.AddListener(() =>
        {
            QuestDescriptionUI.Instance.SetQuestDetail(questData);
            QuestDescriptionUI.Instance.ShowImage();
        });
    }
}
