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

    [Header("Mutually Exclusive Quests")]
    public List<Quest> mutuallyExclusiveQuests; // daftar quest yang harus dihapus jika quest ini selesai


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
    public string objectiveID; // ID lama untuk pencocokan via string
    public string description;
    public ObjectiveType type;
    public int requiredAmount;
    public int currentAmount;

    [Header("ShootObject Settings (Optional)")]
    public GameObject targetObject; // lama (opsional)
    public string targetID; // 🆕 ID unik untuk quest target


    public bool isCompleted => currentAmount >= requiredAmount;
}


public enum ObjectiveType
{
    CollectItem,
    DefeatEnemy,
    DefeatBoss,           // 🆕
    ProtectVIPAndDefeatEnemies, // 🆕
    ProtectVIPAndDefeatBoss,    // 🆕
    ShootObject,          // 🆕
    ReachLocation,
    TalkNPC,
    Custom
}


[System.Serializable]
public class QuestProgress
{
    public Quest quest; //Reference to the quest
    public List<QuestObjective> objectives; //List of objectives for the quest

    public QuestProgress(Quest quest)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>();

        foreach (var obj in quest.objectives)
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                description = obj.description,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0,
                targetObject = obj.targetObject, // ✅ copy target object
                targetID = obj.targetID          // ✅ copy target ID
            });
        }

        // ✅ Debug biar kelihatan target ID hasil copy
        foreach (var o in objectives)
        {
            Debug.Log($"[QuestProgress] Objective '{o.description}' TargetID copied: {o.targetID}");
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