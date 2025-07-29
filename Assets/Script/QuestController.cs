using UnityEngine;
using System.Collections.Generic;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; } // Singleton instance of QuestController
    public List<QuestProgress> activateQuests = new(); // List to hold active quest progress instances
    private QuestUI questUI; // Reference to the QuestUI component

    public List<string> handinQuestIDs = new(); // List to hold quest IDs that can be handed in
   
    private void Awake()
    {
        if (Instance == null)Instance = this; // Set the singleton instance
        else Destroy(gameObject); // Destroy duplicate instances

        questUI = FindObjectOfType<QuestUI>(); // Find the QuestUI component in the scene
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;
    }

    public void AcceptQuest(Quest quest)
    {
        if(IsQuestActive(quest.questID)) return; // If the quest is already active, do nothing

        activateQuests.Add(new QuestProgress(quest)); // Add a new QuestProgress instance for the accepted quest

        CheckInventoryForQuests();        
        questUI.UpdateQuestUI(); // Update the quest UI to reflect the new quest

    }
    
    public bool IsQuestActive(string questID) =>activateQuests.Exists(q => q.QuestID == questID); // Check if a quest with the given ID is active

    public void CheckInventoryForQuests()
    {
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts(); // Get the current item counts from the inventory

        foreach (QuestProgress quest in activateQuests)
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.CollectItem) continue; // Only check collect item objectives
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue; // Parse the objective ID to an integer

                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0; // Get the current amount of the item, limited to the required amount

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount; // Update the current amount of the objective
                    //Debug.Log($"Updated objective {questObjective.description} to {questObjective.currentAmount}/{questObjective.requiredAmount} for quest {progress.quest.name}");
                }
            }
        }

        questUI.UpdateQuestUI();
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID); // Find the quest with the given ID
        return quest != null && quest.objectives.TrueForAll(o => o.isCompleted); // Check if all objectives of the quest are completed
    }

    public void HandInQuest(string questID)
    {
        //Try remove required items

        //Remove quest from quest log

    }

    public bool RemoveRequiredItemsFromInventory(string questID)
    {

    }

    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activateQuests = savedQuests ?? new();// Initialize the active quests with the saved quests or an empty list if null

        CheckInventoryForQuests(); // Check the inventory for any quests that may have been loaded
        questUI.UpdateQuestUI(); // Update the quest UI to reflect the loaded quests
    }
}

