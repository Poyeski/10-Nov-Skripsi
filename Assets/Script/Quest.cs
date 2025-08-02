using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Quests/Quest")] //  
public class Quest : ScriptableObject
{
    public string questID;
    public string questName;
    public string description;
    public Sprite questImage; // ← Tambahkan ini untuk gambar

    public List<QuestObjective> objectives; // List of objectives for the quest
    public List<QuestReward> questRewards; // List of rewards for completing the quest

    public List<Quest> prerequisiteQuests; // ← Quest yang harus diselesaikan dulu sebelum bisa ambil quest ini

    public bool isSecret; // Kalau true, tidak ditampilkan di quest log sampai di-trigger


    //Called when scriptable object is edited in the inspector
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(questID))
        {
            questID = questName + Guid.NewGuid().ToString(); // 
        }
    }

}

[System.Serializable]
public class QuestObjective
{
    public string objectiveID;//Match with item ID that you need to collect, enemy ID That you need to kill etc
    public string description; //Description of the objective
    public ObjectiveType type; //Type of the objective, ex: collect, kill, talk
    public int requiredAmount; //How many items you need to collect, enemies you need to kill etc
    public int currentAmount; //Current amount of items collected, enemies killed etc

    public bool isCompleted => currentAmount >= requiredAmount; //Check if the objective is completed
}

public enum ObjectiveType
{
    CollectItem, //Collect an item
    DefeatEnemy, //Defeat an enemy
    ReachLocation, //Reach a specific location
    TalkNPC, //Talk to a specific NPC
    Custom //Custom objective type, can be used for any other purpose
}

[System.Serializable]
public class QuestProgress
{
    public Quest quest; //Reference to the quest
    public List<QuestObjective> objectives; //List of objectives for the quest

    public QuestProgress(Quest quest)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>(); //

        //Deep copy to avoid modifying the original quest's objectives
        foreach (var obj in quest.objectives)
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                description = obj.description,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0 // Initialize current amount to 0
            });
        }
    }

    public bool IsCompleted => objectives.TrueForAll(o => o.isCompleted); //Check if all objectives are completed

    public string QuestID => quest.questID; //Get the quest ID
}

[System.Serializable]
public class QuestReward
{
    public RewardType type;
    public int rewardID; //ID of the item, experience, gold, etc
    public int amount = 1; //Amount of the reward, ex: 100 gold, 1 item, etc
}

public enum RewardType
{
    Item, //Reward is an item
    Experience, //Reward is experience points
    Gold, //Reward is gold
    Custom //Custom reward type, can be used for any other purpose
}