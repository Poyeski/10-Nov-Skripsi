using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;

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

            questNameText.text = quest.quest.name; // Set the quest name in the UI

            foreach (var objective in quest.objectives)
            {
                Debug.Log($"Objective: {objective.description}, {objective.currentAmount}/{objective.requiredAmount}");

                GameObject objTextGO = Instantiate(objectiveTextPrefab, objectivesList);
                
                //TMP_Text objText = objTextGO.GetComponent<TMP_Text>();
                TMP_Text objText = objTextGO.GetComponentInChildren<TMP_Text>();

                objText.text = $"{objective.description} ({objective.currentAmount} / {objective.requiredAmount})"; // Set the objective text in the UI, ex: "Collect 5 potions (3 / 5)"

                if (objText == null)
                {
                    Debug.LogError("TMP_Text not found in objectiveTextPrefab!");
                }
            }
        }
    }
}
