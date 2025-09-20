using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; } // Singleton instance of QuestController
    public List<QuestProgress> activateQuests = new(); // List to hold active quest progress instances
    private QuestUI questUI; // Reference to the QuestUI component

    public List<string> handinQuestIDs = new(); // List to hold quest IDs that can be handed in

    public List<QuestProgress> cancelledQuests = new(); // 🔹 List quest yang dibatalkan
    


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUI>();
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;

        QuestEvents.OnEnemyDefeated += HandleEnemyDefeated;
        QuestEvents.OnBossDefeated += HandleBossDefeated;
        QuestEvents.OnVIPSurvived += HandleVIPSurvived;

        // Lama
        QuestEvents.OnObjectShot += HandleObjectShot;
        // Baru
        QuestEvents.OnObjectShotObject += HandleObjectShotObject;

        QuestEvents.OnNPCTalked += HandleNPCTalked;

    }

    public void AcceptQuest(Quest quest)
    {
        if (IsQuestActive(quest.questID)) return;

        QuestProgress progress = new QuestProgress(quest);

        // 🔹 Fitur Tambahan: Auto-set jumlah musuh jika requiredAmount = 0
        foreach (var obj in progress.objectives)
        {
            if (obj.requiredAmount == 0)
            {
                if (obj.type == ObjectiveType.DefeatEnemy)
                    obj.requiredAmount = CountObjectsInCurrentArea("Enemy");

                else if (obj.type == ObjectiveType.DefeatBoss)
                    obj.requiredAmount = CountObjectsInCurrentArea("Boss");

                else if (obj.type == ObjectiveType.ProtectVIPAndDefeatEnemies)
                    obj.requiredAmount = CountObjectsInCurrentArea("Enemy");

                else if (obj.type == ObjectiveType.ProtectVIPAndDefeatBoss)
                    obj.requiredAmount = CountObjectsInCurrentArea("Boss");
            }
        }
        activateQuests.Add(progress);

        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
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
        if (!RemoveRequiredItemsFromInventory(questID)) return;

        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest != null)
        {
            CompleteQuest(quest.quest);
            Debug.Log($"Quest {quest.quest.name} completed!");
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
   
    public void CompleteQuest(Quest quest, Quest questCabangDipilih = null)
    {
        // 🔹 REVISI: remove quest hanya jika sudah selesai
        QuestProgress toRemove = activateQuests.Find(q => q.QuestID == quest.questID);
        if (toRemove != null && toRemove.IsCompleted) // ✅ Ditambah pengecekan IsCompleted
        {
            activateQuests.Remove(toRemove);
            handinQuestIDs.Add(quest.questID);

            QuestFlagManager.Instance.SetFlag($"quest_{quest.questID}_completed", true);
        }

        if (quest.mutuallyExclusiveQuests != null && quest.mutuallyExclusiveQuests.Count > 0)
        {
            foreach (var exclQuest in quest.mutuallyExclusiveQuests)
            {
                if (questCabangDipilih != null && exclQuest.questID == questCabangDipilih.questID)
                    continue;

                QuestProgress exclToRemove = activateQuests.Find(q => q.QuestID == exclQuest.questID);
                if (exclToRemove != null)
                {
                    if (exclToRemove.quest.cancelType == CancelType.None)
                        exclToRemove.quest.cancelType = CancelType.Bypassed;

                    activateQuests.Remove(exclToRemove);
                    cancelledQuests.Add(exclToRemove);

                    // 🔹 NEW: Set flag untuk quest yang dibypass
                    QuestFlagManager.Instance.SetFlag($"quest_{exclQuest.questID}_bypassed", true);
                }
            }
        }
        questUI.UpdateQuestUI();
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

    private int CountObjectsInCurrentArea(string tag)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return 0;

        // Cari MapBounds tempat player berada
        BoxCollider2D[] allBounds = FindObjectsOfType<BoxCollider2D>();
        BoxCollider2D playerArea = allBounds.FirstOrDefault(b => b.OverlapPoint(player.transform.position) && b.transform.parent != null && b.transform.parent.name.Contains("MapBounds"));

        if (playerArea == null)
        {
            Debug.LogWarning($"[QuestController] Player tidak berada di dalam MapBounds. Tidak bisa auto-count {tag}.");
            return 0;
        }

        // Hitung jumlah object dengan tag tersebut yang berada di dalam boundary
        GameObject[] allTargets = GameObject.FindGameObjectsWithTag(tag);
        int count = allTargets.Count(obj => playerArea.OverlapPoint(obj.transform.position));

        Debug.Log($"[QuestController] Auto-set jumlah {tag}: {count} di area {playerArea.name}");
        return count;
    }


    private void OnEnable()
    {
        DialogueController.OnDialogueEnded += HandleDialogueEnded;
        
    }

    private void OnDisable()
    {
        DialogueController.OnDialogueEnded -= HandleDialogueEnded;
    }

    // ✅ NEW FUNCTION
    private void HandleDialogueEnded(NPCDialogue dialogue, int lastDialogueIndex)
    {
        //if (dialogue == null || dialogue.quest == null) return;

        //string questID = dialogue.quest.questID;

        if (dialogue == null) return;

        // 1️⃣ Accept the main quest (sekarang sudah ada)
        if (dialogue.quest != null)
        {
            string questID = dialogue.quest.questID;
            if (!IsQuestActive(questID) && !IsQuestCompleted(questID) && !IsQuestHandedIn(questID))
            {
                AcceptQuest(dialogue.quest);
                Debug.Log($"[QuestController] Quest {dialogue.quest.questName} auto-accepted setelah dialogue end");
            }
        }

        // 2️⃣ Accept follow-up quests
        //if (dialogue.followUpQuests != null && dialogue.followUpQuests.Length > 0)
        //{
        //    foreach (var followUpQuest in dialogue.followUpQuests)
        //    {
        //        if (followUpQuest == null) continue;

        //        if (!IsQuestActive(followUpQuest.questID) &&
        //            !IsQuestCompleted(followUpQuest.questID) &&
        //            !IsQuestHandedIn(followUpQuest.questID))
        //        {
        //            AcceptQuest(followUpQuest);
        //            Debug.Log($"[QuestController] Follow-up quest {followUpQuest.questName} auto-accepted setelah dialogue end");
        //        }
        //    }
        //}

        if (dialogue == null) return;

        // Sekarang lastDialogueIndex ada
        foreach (var followUp in dialogue.followUpQuests)
        {
            if (lastDialogueIndex == followUp.triggerDialogueIndex)
            {
                if (!IsQuestActive(followUp.quest.questID) && !IsQuestCompleted(followUp.quest.questID))
                {
                    AcceptQuest(followUp.quest);
                }
            }
        }
    }


    //--------------------//
    //HANDLER QUEST EVENTS//
    //--------------------//

    private void HandleEnemyDefeated(string enemyID)
    {
        foreach (var quest in activateQuests)
        {
            foreach (var obj in quest.objectives)
            {
                if (obj.type == ObjectiveType.DefeatEnemy)
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
                else if (obj.type == ObjectiveType.ProtectVIPAndDefeatEnemies)
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
            }
        }
        questUI.UpdateQuestUI();
    }

    private void HandleBossDefeated(string bossID)
    {
        foreach (var quest in activateQuests)
        {
            foreach (var obj in quest.objectives)
            {
                if (obj.type == ObjectiveType.DefeatBoss)
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
                else if (obj.type == ObjectiveType.ProtectVIPAndDefeatBoss)
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
            }
        }
        questUI.UpdateQuestUI();
    }

    private void HandleVIPSurvived()
    {
        foreach (var quest in activateQuests)
        {
            foreach (var obj in quest.objectives)
            {
                // Flag ini bisa dipakai kalau mau pastikan VIP hidup
                if (obj.type == ObjectiveType.ProtectVIPAndDefeatEnemies || obj.type == ObjectiveType.ProtectVIPAndDefeatBoss)
                {
                    // Bisa set currentAmount ke requiredAmount kalau hanya butuh VIP survive
                    // Kalau perlu kombinasi, biarkan ini kosong dan hanya sebagai tanda
                }
            }
        }
        questUI.UpdateQuestUI();
    }

    private void HandleObjectShot(string objectID)
    {
        foreach (var quest in activateQuests)
        {
            foreach (var obj in quest.objectives)
            {
                if (obj.type == ObjectiveType.ShootObject && obj.targetObject == null && obj.objectiveID == objectID)
                {
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
                }
            }
        }
        questUI.UpdateQuestUI();
    }

    // 🆕 Handler untuk GameObject langsung
    private void HandleObjectShotObject(GameObject shotObject)
    {
        Debug.Log($"[QuestController] Event ObjectShotObject untuk {shotObject.name}");

        QuestTargetID targetComp = shotObject.GetComponent<QuestTargetID>();
        if (targetComp == null)
        {
            Debug.LogWarning("[QuestController] Object ditembak tidak punya QuestTargetID!");
            return;
        }
        Debug.Log($"[QuestController] TargetID ditemukan: {targetComp.targetID}");

        foreach (var quest in activateQuests)
        {
            foreach (var obj in quest.objectives)
            {
                // Hanya untuk tipe ShootObject
                if (obj.type != ObjectiveType.ShootObject) continue;

                bool match = false;

                // 1️⃣ Prioritas utama: targetID di quest diisi dan cocok
                if (!string.IsNullOrEmpty(obj.targetID))
                {
                    match = targetComp.targetID == obj.targetID;
                }
                // 2️⃣ Fallback: kalau targetID kosong, coba pakai objectiveID
                else if (!string.IsNullOrEmpty(obj.objectiveID))
                {
                    match = targetComp.targetID == obj.objectiveID;
                }
                // 3️⃣ Fallback: kalau targetObject di quest diisi
                else if (obj.targetObject != null)
                {
                    match = shotObject.name == obj.targetObject.name;
                }

                Debug.Log($"[QuestController] Cek objective {obj.description} - Match? {match}");

                if (match)
                {
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
                    Debug.Log($"[QuestController] Quest '{quest.quest.questName}' progress: {obj.currentAmount}/{obj.requiredAmount}");
                }
            }
        }
        questUI.UpdateQuestUI();
    }

    private void HandleNPCTalked(string npcID)
    {
        Debug.Log($"[HandleNPCTalked] Player berbicara dengan NPC ID: {npcID}");

        List<(Quest questAwal, Quest questCabang)> questToProcess = new();

        List<Quest> questsToComplete = new();

        foreach (var quest in activateQuests.ToList())
        {
            bool questJustCompleted = false;

            // Tandai objektif yang cocok complete
            foreach (var obj in quest.objectives)
            {
                if (obj.type == ObjectiveType.TalkNPC && obj.objectiveID == npcID && !obj.isCompleted)
                {
                    obj.currentAmount = obj.requiredAmount;
                    questJustCompleted = true;
                    Debug.Log($"[HandleNPCTalked] Objective '{obj.description}' ({npcID}) completed untuk quest '{quest.quest.questName}'");
                }
            }

            // Setelah objective TalkNPC selesai
            if (questJustCompleted)
            {
                // 🔹 TAMBAHAN: panggil CompleteQuest agar quest hilang dari UI
                CompleteQuest(quest.quest); // ✅ Ditambah
            }

            // Kalau quest ini punya cabang
            if (questJustCompleted &&
                quest.quest.mutuallyExclusiveQuests != null &&
                quest.quest.mutuallyExclusiveQuests.Count > 0)
            {
                Quest questCabang = null;

                // Cari quest cabang berdasarkan nama NPC
                questCabang = quest.quest.mutuallyExclusiveQuests
                    .FirstOrDefault(q => q.questName.Replace(" ", "").ToLower().Contains(npcID.Replace("NPC", "").ToLower()));

                // Kalau belum ketemu, coba match dengan objektif TalkNPC di quest cabang
                if (questCabang == null)
                {
                    questCabang = quest.quest.mutuallyExclusiveQuests
                        .FirstOrDefault(q => q.objectives.Any(o => o.type == ObjectiveType.TalkNPC && o.objectiveID == npcID));
                }

                // Kalau tetap null, fallback ke default
                if (questCabang == null)
                {
                    questCabang = quest.quest.mutuallyExclusiveQuests.FirstOrDefault();
                    Debug.LogWarning($"[HandleNPCTalked] Tidak bisa menemukan quest cabang spesifik untuk NPC {npcID}. Default: {questCabang?.questName}");
                }

                if (questCabang != null)
                {
                    questToProcess.Add((quest.quest, questCabang));
                }
            }
        }

        // Setelah loop
        foreach (var q in questsToComplete)
        {
            CompleteQuest(q); // ✅ tidak error lagi
        }

        // Eksekusi langsung: quest awal hilang, quest cabang masuk
        foreach (var (questAwal, questCabang) in questToProcess)
        {
            Debug.Log($"[HandleNPCTalked] Ganti quest '{questAwal.questName}' ➡ '{questCabang.questName}'");

            CompleteQuest(questAwal, questCabang);
            AcceptQuest(questCabang);

            // Auto switch UI
            QuestDescriptionUI.Instance?.SetQuestDetail(questCabang);
            QuestDescriptionUI.Instance?.ShowImage();
        }
        questUI.UpdateQuestUI();
    }
}

