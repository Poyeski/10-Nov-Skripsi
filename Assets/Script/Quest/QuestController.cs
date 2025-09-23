using UnityEngine;
using System.Collections.Generic;
using System.Linq;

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
        //if (IsQuestActive(quest.questID)) return;

        //QuestProgress progress = new QuestProgress(quest);

        //// 🔹 Fitur Tambahan: Auto-set jumlah musuh jika requiredAmount = 0
        //foreach (var obj in progress.objectives)
        //{
        //    if (obj.requiredAmount == 0)
        //    {
        //        if (obj.type == ObjectiveType.DefeatEnemy)
        //            obj.requiredAmount = CountObjectsInCurrentArea("Enemy");

        //        else if (obj.type == ObjectiveType.DefeatBoss)
        //            obj.requiredAmount = CountObjectsInCurrentArea("Boss");

        //        else if (obj.type == ObjectiveType.ProtectVIPAndDefeatEnemies)
        //            obj.requiredAmount = CountObjectsInCurrentArea("Enemy");

        //        else if (obj.type == ObjectiveType.ProtectVIPAndDefeatBoss)
        //            obj.requiredAmount = CountObjectsInCurrentArea("Boss");

        //        if (obj.type == ObjectiveType.TalkNPC)
        //            obj.currentAmount = 0;
        //    }
        //}
        //activateQuests.Add(progress);

        //CheckInventoryForQuests();
        //questUI.UpdateQuestUI();
        // COMMENT: Guard - jangan accept quest yang sudah hand-in atau sudah dibypass/cancelled
        if (IsQuestHandedIn(quest.questID))
        {
            Debug.Log($"[QuestController] Tidak bisa accept {quest.questName} karena sudah handed-in.");
            return;
        }

        // jika sudah ada flag bypassed, jangan accept lagi
        if (QuestFlagManager.Instance.GetFlag($"quest_{quest.questID}_bypassed"))
        {
            Debug.Log($"[QuestController] Tidak bisa accept {quest.questName} karena sudah bypassed (flag).");
            return;
        }

        // jika quest sudah di cancelledQuests list, jangan accept
        if (cancelledQuests.Any(c => c.quest.questID == quest.questID))
        {
            Debug.Log($"[QuestController] Tidak bisa accept {quest.questName} karena sudah dibatalkan/bypassed.");
            return;
        }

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

                if (obj.type == ObjectiveType.TalkNPC)
                    obj.currentAmount = 0;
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
        QuestProgress toRemove = activateQuests.Find(q => q.QuestID == quest.questID);

        bool consideredCompleted = false;

        // COMMENT: Jika quest ada di active list dan IsCompleted => normal completed
        if (toRemove != null && toRemove.IsCompleted)
        {
            consideredCompleted = true;
        }
        else if (toRemove != null && quest.completionMode == QuestCompletionMode.Any)
        {
            // COMMENT: special mode 'Any' -> complete if any objective isCompleted
            if (toRemove.objectives.Any(o => o.isCompleted))
                consideredCompleted = true;
        }
        else
        {
            // COMMENT: Fallback: if no active quest progress but quest flagged completed (handed in) or flagged by name
            // we do not auto-complete here — only active quests are processed
        }

        if (consideredCompleted && toRemove != null)
        {
            // COMMENT: Remove from active quests
            activateQuests.Remove(toRemove);

            // COMMENT: Handle hand-in vs auto-complete
            if (quest.requireHandIn)
            {
                handinQuestIDs.Add(quest.questID);
                Debug.Log($"[QuestController] Quest {quest.questName} selesai, menunggu hand-in ke NPC");
            }
            else
            {
                QuestFlagManager.Instance.SetFlag($"quest_{quest.questID}_completed", true);
                Debug.Log($"[QuestController] Quest {quest.questName} auto-completed tanpa hand-in");
            }
        }


        // COMMENT: Proses mutually exclusive quests (bypass/cancel)
        if (quest.mutuallyExclusiveQuests != null && quest.mutuallyExclusiveQuests.Count > 0)
        {
            foreach (var exclQuest in quest.mutuallyExclusiveQuests)
            {
                // COMMENT: Skip cabang yang dipilih (jika ada)
                if (questCabangDipilih != null && exclQuest.questID == questCabangDipilih.questID)
                    continue;

                // Try find if that exclusive quest is active
                QuestProgress exclToRemove = activateQuests.Find(q => q.QuestID == exclQuest.questID);

                if (exclToRemove != null)
                {
                    // COMMENT: if active -> mark cancelType on the quest instance, move to cancelledQuests
                    if (exclToRemove.quest.cancelType == CancelType.None)
                        exclToRemove.quest.cancelType = CancelType.Bypassed;

                    activateQuests.Remove(exclToRemove);
                    cancelledQuests.Add(exclToRemove);
                    QuestFlagManager.Instance.SetFlag($"quest_{exclQuest.questID}_bypassed", true);

                    Debug.Log($"[QuestController] Exclusive quest {exclQuest.questName} removed (Bypassed)");
                }
                else
                {
                    // COMMENT: If exclusives not active, optionally add a placeholder to cancelledQuests so UI/state can show it's bypassed.
                    // This avoids the situation where user still can accept the other branch unexpectedly.
                    // Only add placeholder if not already in cancelledQuests or handin list
                    bool alreadyCancelled = cancelledQuests.Any(c => c.quest.questID == exclQuest.questID);
                    bool alreadyHanded = handinQuestIDs.Contains(exclQuest.questID);
                    bool alreadyFlaggedBypassed = QuestFlagManager.Instance.GetFlag($"quest_{exclQuest.questID}_bypassed");

                    if (!alreadyCancelled && !alreadyHanded && !alreadyFlaggedBypassed)
                    {
                        QuestProgress placeholder = new QuestProgress(exclQuest);
                        placeholder.objectives.ForEach(o => o.currentAmount = 0); // reset progress for placeholder
                                                                                  // mark placeholder cancel type on the quest SO (affects UI labeling)
                        if (placeholder.quest.cancelType == CancelType.None)
                            placeholder.quest.cancelType = CancelType.Bypassed;

                        cancelledQuests.Add(placeholder);
                        QuestFlagManager.Instance.SetFlag($"quest_{exclQuest.questID}_bypassed", true);

                        Debug.Log($"[QuestController] Exclusive quest (not active) {exclQuest.questName} marked Bypassed (placeholder added)");
                    }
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
    private void HandleDialogueEnded(NPCDialogue dialogue)
    {
        if (dialogue == null || dialogue.quest == null) return;

        string questID = dialogue.quest.questID;

        // cek apakah quest sudah pernah aktif
        if (!IsQuestActive(questID) && !IsQuestCompleted(questID) && !IsQuestHandedIn(questID))
        {
            AcceptQuest(dialogue.quest);
            Debug.Log($"[QuestController] Quest {dialogue.quest.questName} auto-accepted setelah dialogue end");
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
        //Debug.Log($"[HandleNPCTalked] Player berbicara dengan NPC ID: {npcID}");

        //List<(Quest questAwal, Quest questCabang)> questToProcess = new();

        //List<Quest> questsToComplete = new();

        //foreach (var quest in activateQuests.ToList())
        //{
        //    bool questJustCompleted = false;

        //    // Tandai objektif yang cocok complete
        //    foreach (var obj in quest.objectives)
        //    {
        //        if (obj.type == ObjectiveType.TalkNPC && obj.objectiveID == npcID && !obj.isCompleted)
        //        {
        //            obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount); // REVISI: naik +1 saja
        //            questJustCompleted = true;
        //            Debug.Log($"[HandleNPCTalked] Objective '{obj.description}' ({npcID}) progress: {obj.currentAmount}/{obj.requiredAmount}");
        //        }
        //    }

        //    // Setelah objective TalkNPC selesai
        //    if (questJustCompleted)
        //    {
        //        //// 🔹 TAMBAHAN: panggil CompleteQuest agar quest hilang dari UI
        //        //CompleteQuest(quest.quest); // ✅ Ditambah

        //        if (quest.quest.requireHandIn)
        //        {
        //            // Kalau quest butuh hand-in → masuk ke daftar hand-in, belum auto complete
        //            handinQuestIDs.Add(quest.quest.questID);
        //            Debug.Log($"[HandleNPCTalked] Quest '{quest.quest.questName}' selesai, menunggu hand-in ke NPC quest giver.");
        //        }
        //        else
        //        {
        //            // Kalau tidak butuh hand-in → langsung complete
        //            CompleteQuest(quest.quest);
        //            Debug.Log($"[HandleNPCTalked] Quest '{quest.quest.questName}' auto-complete tanpa hand-in.");
        //        }
        //    }

        //    // Kalau quest ini punya cabang
        //    if (questJustCompleted &&
        //        quest.quest.mutuallyExclusiveQuests != null &&
        //        quest.quest.mutuallyExclusiveQuests.Count > 0)
        //    {
        //        Quest questCabang = null;

        //        // Cari quest cabang berdasarkan nama NPC
        //        questCabang = quest.quest.mutuallyExclusiveQuests
        //            .FirstOrDefault(q => q.questName.Replace(" ", "").ToLower().Contains(npcID.Replace("NPC", "").ToLower()));

        //        // Kalau belum ketemu, coba match dengan objektif TalkNPC di quest cabang
        //        if (questCabang == null)
        //        {
        //            questCabang = quest.quest.mutuallyExclusiveQuests
        //                .FirstOrDefault(q => q.objectives.Any(o => o.type == ObjectiveType.TalkNPC && o.objectiveID == npcID));
        //        }

        //        // Kalau tetap null, fallback ke default
        //        if (questCabang == null)
        //        {
        //            questCabang = quest.quest.mutuallyExclusiveQuests.FirstOrDefault();
        //            Debug.LogWarning($"[HandleNPCTalked] Tidak bisa menemukan quest cabang spesifik untuk NPC {npcID}. Default: {questCabang?.questName}");
        //        }

        //        if (questCabang != null)
        //        {
        //            questToProcess.Add((quest.quest, questCabang));
        //        }
        //    }
        //}

        //// Setelah loop
        //foreach (var q in questsToComplete)
        //{
        //    CompleteQuest(q); // ✅ tidak error lagi
        //}

        //// Eksekusi langsung: quest awal hilang, quest cabang masuk
        //foreach (var (questAwal, questCabang) in questToProcess)
        //{
        //    Debug.Log($"[HandleNPCTalked] Ganti quest '{questAwal.questName}' ➡ '{questCabang.questName}'");

        //    CompleteQuest(questAwal, questCabang);
        //    AcceptQuest(questCabang);

        //    // Auto switch UI
        //    QuestDescriptionUI.Instance?.SetQuestDetail(questCabang);
        //    QuestDescriptionUI.Instance?.ShowImage();
        //}

        Debug.Log($"[HandleNPCTalked] Player berbicara dengan NPC ID: {npcID}");

        // List untuk menampung quest cabang yang akan diproses setelah loop utama
        List<(Quest questAwal, Quest questCabang)> questToProcess = new();

        foreach (var quest in activateQuests.ToList()) // QuestProgress
        {
            bool thisObjectiveProgressed = false;

            // Tandai objektif yang cocok naik progress (+1)
            foreach (var obj in quest.objectives)
            {
                if (obj.type == ObjectiveType.TalkNPC && obj.objectiveID == npcID && !obj.isCompleted)
                {
                    obj.currentAmount = Mathf.Min(obj.currentAmount + 1, obj.requiredAmount);
                    thisObjectiveProgressed = true;
                    Debug.Log($"[HandleNPCTalked] Objective '{obj.description}' ({npcID}) progress: {obj.currentAmount}/{obj.requiredAmount}");
                }
            }

            if (!thisObjectiveProgressed) continue; // tidak ada progress, lanjut quest berikutnya

            // Tentukan apakah quest dianggap selesai
            bool isConsideredFinished = false;

            // REVISI: akses properti Quest melalui quest.quest
            if (quest.quest.completionMode == QuestCompletionMode.All)
            {
                if (quest.objectives.All(o => o.isCompleted))
                    isConsideredFinished = true;
            }
            else if (quest.quest.completionMode == QuestCompletionMode.Any)
            {
                if (quest.objectives.Any(o => o.isCompleted))
                    isConsideredFinished = true;
            }

            if (isConsideredFinished)
            {
                // REVISI: gunakan quest.quest untuk akses requireHandIn
                if (quest.quest.requireHandIn)
                {
                    if (!handinQuestIDs.Contains(quest.quest.questID))
                    {
                        handinQuestIDs.Add(quest.quest.questID);
                        Debug.Log($"[HandleNPCTalked] Quest '{quest.quest.questName}' selesai, menunggu hand-in ke NPC quest giver.");
                    }
                }
                else
                {
                    // REVISI: langsung completeQuest gunakan Quest bukan QuestProgress
                    CompleteQuest(quest.quest);
                    Debug.Log($"[HandleNPCTalked] Quest '{quest.quest.questName}' auto-complete tanpa hand-in.");
                }

                // REVISI: proses mutually exclusive quests (quest cabang)
                if (quest.quest.mutuallyExclusiveQuests != null && quest.quest.mutuallyExclusiveQuests.Count > 0)
                {
                    Quest questCabang = null;

                    // Cari quest cabang berdasarkan nama NPC
                    questCabang = quest.quest.mutuallyExclusiveQuests
                        .FirstOrDefault(q => q.questName.Replace(" ", "").ToLower().Contains(npcID.Replace("NPC", "").ToLower()));

                    // fallback: match berdasarkan objektif TalkNPC
                    if (questCabang == null)
                    {
                        questCabang = quest.quest.mutuallyExclusiveQuests
                            .FirstOrDefault(q => q.objectives.Any(o => o.type == ObjectiveType.TalkNPC && o.objectiveID == npcID));
                    }

                    // fallback default: ambil quest pertama
                    if (questCabang == null)
                    {
                        questCabang = quest.quest.mutuallyExclusiveQuests.FirstOrDefault();
                        Debug.LogWarning($"[HandleNPCTalked] Tidak bisa menemukan quest cabang spesifik untuk NPC {npcID}. Default: {questCabang?.questName}");
                    }

                    if (questCabang != null)
                    {
                        // REVISI: simpan Quest, bukan QuestProgress, untuk diproses setelah loop
                        questToProcess.Add((quest.quest, questCabang));
                    }
                }
            }
        }

        // Eksekusi branch processing setelah loop
        foreach (var (questAwal, questCabang) in questToProcess)
        {
            Debug.Log($"[HandleNPCTalked] Ganti quest '{questAwal.questName}' ➡ '{questCabang.questName}'");

            // REVISI: pass questCabang ke CompleteQuest agar skip branch jika diperlukan
            CompleteQuest(questAwal, questCabang);

            // REVISI: terima quest cabang jika syarat terpenuhi
            if (CanAcceptQuest(questCabang))
            {
                AcceptQuest(questCabang);
                QuestDescriptionUI.Instance?.SetQuestDetail(questCabang);
                QuestDescriptionUI.Instance?.ShowImage();
            }
        }

        questUI.UpdateQuestUI();
    }
}

