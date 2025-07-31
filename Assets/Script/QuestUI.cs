using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // ← Tambahkan ini


public class QuestUI : MonoBehaviour
{
    public Transform questListContent; // Reference to the UI element that will hold the list of quests
    public GameObject questEntryPrefab; // Prefab for each quest entry in the UI
    public GameObject objectiveTextPrefab; // Prefab for each objective text in the UI

    //USE THIS CODE ONLY WHEN YOU WANT TO TEST QUEST UI WITH TEST QUESTS
    //public Quest testQuest;// Reference to a test quest for demonstration purposes
    //public int testQuestAmount;// Amount of test quests to display in the UI
    //private List<QuestProgress> testQuests = new();// List to hold the quest progress instances

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //USE THIS CODE ONLY WHEN YOU WANT TO TEST QUEST UI WITH TEST QUESTS
        //for (int i = 0; i < testQuestAmount; i++)
        //{
        //    testQuests.Add(new QuestProgress(testQuest)); // Create a new instance of QuestProgress for each test quest
        //}

        UpdateQuestUI(); // Call the method to update the quest UI with the test quests
    }

    public void UpdateQuestUI()
    {
        //Destroy existing quest entries in the UI
        foreach (Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

        //build quest entries in the UI
        foreach (var quest in QuestController.Instance.activateQuests)
        {
            GameObject entry = Instantiate(questEntryPrefab, questListContent);
            TMP_Text questNameText = entry.transform.Find("QuestNameText").GetComponent<TMP_Text>();
            Transform objectivesList = entry.transform.Find("ObjectiveList").transform;

            questNameText.text = quest.quest.name;

            foreach (var objective in quest.objectives)
            {
                GameObject objTextGO = Instantiate(objectiveTextPrefab, objectivesList);
                TMP_Text objText = objTextGO.GetComponentInChildren<TMP_Text>();
                objText.text = $"{objective.description} ({objective.currentAmount} / {objective.requiredAmount})";
            }

            // ← Taruh di sini, setelah semua objektif dimuat, cukup sekali
            Button entryButton = entry.GetComponent<Button>();
            if (entryButton == null)
            {
                entryButton = entry.AddComponent<Button>();
            }

            Quest questData = quest.quest;
            entryButton.onClick.AddListener(() =>
            {
                QuestDescriptionUI.Instance.SetQuestDetail(questData);
                QuestDescriptionUI.Instance.ShowImage();
            });
        }

        // Jika tidak ada quest aktif, bersihkan QuestDescriptionPage
        if (QuestController.Instance.activateQuests.Count == 0)
        {
            QuestDescriptionUI.Instance?.Clear();
        }
    }
}
