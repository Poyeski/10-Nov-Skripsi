using UnityEngine;
using System.Collections.Generic;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; } // Singleton instance of QuestController
    public List<QuestProgress> activateQuests = new(); // List to hold active quest progress instances
    private QuestUI questUI; // Reference to the QuestUI component

    private void Awake()
    {
        if (Instance == null)Instance = this; // Set the singleton instance
        else Destroy(gameObject); // Destroy duplicate instances

        questUI = FindObjectOfType<QuestUI>(); // Find the QuestUI component in the scene
    }

    public void AcceptQuest(Quest quest)
    {
        if(IsQuestActive(quest.questID)) return; // If the quest is already active, do nothing


        activateQuests.Add(new QuestProgress(quest)); // Add a new QuestProgress instance for the accepted quest
        questUI.UpdateQuestUI(); // Update the quest UI to reflect the new quest

    }
    
    public bool IsQuestActive(string questID) =>
        activateQuests.Exists(q => q.QuestID == questID); // Check if a quest with the given ID is active
}
