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
        Debug.Log(activateQuests.Count);
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID); // Find the quest with the given ID
        return quest != null && quest.objectives.TrueForAll(o => o.isCompleted); // Check if all objectives of the quest are completed
        

    }

    public void HandInQuest(string questID)
    {
        //Try remove required items
        if (!RemoveRequiredItemsFromInventory(questID))
        {
            //Quest could't be completed - missing items
            return; // If unable to remove required items, do not hand in the quest
        }

        //Remove quest from quest log
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID); // Find the quest with the given ID
        if (quest != null)
        {
            activateQuests.Remove(quest); // Remove the quest from the active quests list
            handinQuestIDs.Add(questID); // Add the quest ID to the hand-in list
            questUI.UpdateQuestUI(); // Update the quest UI to reflect the changes
            Debug.Log($"Quest {quest.quest.name} has been handed in successfully!"); // Log the successful hand-in of the quest
        }
    }

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestIDs.Contains(questID); // Check if the quest ID is in the hand-in list
    }

    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID); // Find the quest with the given ID
        if (quest == null) return false;

        Dictionary<int, int> requiredItems = new();

        //Item requirements from objectives
        foreach (QuestObjective objective in quest.objectives)
        {
            if(objective.type == ObjectiveType.CollectItem && int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount; //ex: potion 5/5 stored as 1 (itemID), 5( as required amount)
            }
        }

        //verivy we have items
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts(); 
        foreach(var item in requiredItems)
        {
            //
            if(itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false; // 
            }
        }

        //remove required items from inventory
        foreach(var itemRequirement in requiredItems)
        {
            //RemoveItemsFromInventory
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value); // Remove the required amount of the item from the inventory
        }

        return true;
    }

    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activateQuests = savedQuests ?? new();// Initialize the active quests with the saved quests or an empty list if null

        CheckInventoryForQuests(); // Check the inventory for any quests that may have been loaded
        questUI.UpdateQuestUI(); // Update the quest UI to reflect the loaded quests
    }

    public bool CanAcceptQuest(Quest quest)
    {
        if (quest.prerequisiteQuests == null || quest.prerequisiteQuests.Count == 0)
            return true;

        foreach (var pre in quest.prerequisiteQuests)
        {
            if (!IsQuestHandedIn(pre.questID)) return false;
        }

        return true;
    }

}

