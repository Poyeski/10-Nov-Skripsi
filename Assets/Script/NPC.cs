// todo: dialogueData keganti dengan yang mungkin tadi adalah default dialogue dan reinterract dialogue
// (ada pada fungsi interract). 
// Solusi: 
// * Bikin currentDialogueData sebagai penanda apakah benar benar dialogue yang aktif.
// (aktif dalam konteks di sini adalah seperti quest)

// note: dialogueData sekarang digunakan sebagai penyimpanan dialogue sebenaranya yang seharusnya temporary

using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class NPC : MonoBehaviour, IInteractable
{
    [Header("NPC Display Settings")]
    public string npcName = "Default Name";
    public Sprite npcPortrait;

    [Header("Dialogue & Quest")]
    //baru
    public NPCDialogue dialogueData;
    private NPCDialogue currentDialogueData;                     // ADDED: runtime dialogue pointer
    private DialogueController dialogueUI;
    private Quest currentQuest;                                  // ADDED: quest yang diberikan di runtime
    //lama
    private int dialogueIndex;
    private bool isTyping, isDialogueActive, waitingForPlayerInput;
    public NPCDialogue defaultDialogue; // assign di inspector
    

    [Header("Debug Settings")]
    public bool enableDebug = true; // Toggle debug di Inspector

    private enum QuestState { NotStarted, InProgress, Completed }
    private QuestState questState = QuestState.NotStarted;

    private Coroutine currentLineCoroutine;

    private bool hasFinishedDialogue = false;

    //baru
    private void Start()
    {
        dialogueUI = DialogueController.Instance;

        // Inisialisasi currentDialogueData ke data inspector default
        currentDialogueData = dialogueData;

        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
            CharacterUIController.Instance.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);

        DebugLog("NPC Start Initialized");
    }

    private void DebugLog(string message)
    {
        if (enableDebug)
            Debug.Log($"[NPC Debug] {message}");
    }

    public bool CanInteract() => !isDialogueActive;

    public void Interact()
    {
        if ((PauseController.IsGamePaused && !isDialogueActive))
            return;
        //baru
        NPCDialogue activeDialogue = GetActiveDialogue();
        if (activeDialogue == null)
        {
            Debug.Log($"[NPC] {npcName}: tidak ada dialogue yang bisa ditampilkan");

            if (hasFinishedDialogue && dialogueData.reInteractLines != null && dialogueData.reInteractLines.Length > 0)
            {
                dialogueIndex = 0;
                isDialogueActive = true;

                // Buat dummy dialogue untuk re-interact -> assign ke currentDialogueData (JANGAN timpa dialogueData)
                NPCDialogue reInteractDialogue = ScriptableObject.CreateInstance<NPCDialogue>();
                reInteractDialogue.npcName = dialogueData.npcName;
                reInteractDialogue.npcPortrait = dialogueData.npcPortrait;
                reInteractDialogue.dialogueLines = dialogueData.reInteractLines;
                reInteractDialogue.autoProgressLines = new bool[dialogueData.reInteractLines.Length];
                reInteractDialogue.endDialogueLines = new bool[dialogueData.reInteractLines.Length];
                reInteractDialogue.voiceSound = dialogueData.voiceSound;
                reInteractDialogue.voicePitch = dialogueData.voicePitch;
                reInteractDialogue.typingSpeed = dialogueData.typingSpeed;

                currentDialogueData = reInteractDialogue; // <-- CHANGED: pakai currentDialogueData

                dialogueUI.SetCharacterInfo(currentDialogueData.npcName, currentDialogueData.npcPortrait);
                dialogueUI.ShowDialogueUI(true);
                PauseController.SetPause(true);

                StartDialogue();
            }

            return;
        }
        //baru
        // selain itu, gunakan activeDialogue sebagai currentDialogueData — jangan timpa dialogueData
        currentDialogueData = activeDialogue;

        // Show UI pakai currentDialogueData
        if (currentDialogueData.displayMode == CharacterUIDisplayMode.OnInteract)
            CharacterUIController.Instance?.ShowNPC(currentDialogueData.npcName, currentDialogueData.npcPortrait, currentDialogueData);

        if (!isDialogueActive)
        {
            StartDialogue();

            if (currentDialogueData.setFlagOnStart != null)
            {
                QuestFlagManager.Instance.SetFlag(currentDialogueData.setFlagOnStart.flagID, currentDialogueData.setFlagValue);
            }
        }
        //lama
        else
        {
            if (isTyping)
            {
                if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
                dialogueUI.SetDialogueText(GetCurrentDialogueLine());
                isTyping = false;

                if (waitingForPlayerInput) return;
            }
            else if (waitingForPlayerInput)
            {
                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    waitingForPlayerInput = false;
                    DisplayCurrentLine();
                    DebugLog($"Player pressed E, continuing dialogue index {dialogueIndex}");
                }
            }
            else
            {
                NextLine();
            }
        }
    }

    private NPCDialogue GetActiveDialogue()
    {
        // Tetap gunakan dialogueData (inspector) untuk memeriksa requirement / re-interact.
        // Fungsi tetap mengembalikan NPCDialogue yang harus dipakai (bisa dummy re-interact).
        // PENTING: Interact() sekarang harus men-assign hasilnya ke currentDialogueData (lihat Interact()).
        if (CanUseReInteractLines())
        {
            // kembalikan dummy dialogue re-interact
            NPCDialogue reInteractDialogue = ScriptableObject.CreateInstance<NPCDialogue>();
            reInteractDialogue.npcName = dialogueData.npcName;
            reInteractDialogue.npcPortrait = dialogueData.npcPortrait;
            reInteractDialogue.dialogueLines = dialogueData.reInteractLines;
            reInteractDialogue.autoProgressLines = new bool[dialogueData.reInteractLines.Length];
            reInteractDialogue.endDialogueLines = new bool[dialogueData.reInteractLines.Length];
            return reInteractDialogue;
        }

        NPCDialogue activeDialogue = dialogueData;

        // ✅ Periksa quest requirement
        if (dialogueData != null && dialogueData.requiredQuest != null)
        {
            string reqQuestID = dialogueData.requiredQuest.questID;
            bool questOk = dialogueData.requireQuestCompleted
                ? QuestController.Instance.IsQuestHandedIn(reqQuestID) // ✅ pakai HandedIn, bukan Completed
                : QuestController.Instance.IsQuestActive(reqQuestID) || QuestController.Instance.IsQuestCompleted(reqQuestID);


            if (!questOk)
            {
                if (defaultDialogue != null) return defaultDialogue;
                else return null;
            }
        }

        // ✅ Periksa flag requirement
        if (dialogueData != null && dialogueData.requiredFlag != null)
        {
            bool flagOk = QuestFlagManager.Instance.GetFlag(dialogueData.requiredFlag.flagID) == dialogueData.requiredFlagValue;
            if (!flagOk) return defaultDialogue ?? null;
        }

        return activeDialogue;
    }

    //baru
    private bool CanUseReInteractLines()
    {
        if (!hasFinishedDialogue) return false;
        if (dialogueData.reInteractLines == null || dialogueData.reInteractLines.Length == 0) return false;

        // pastikan quest sudah di-HAND IN, bukan sekadar completed
        if (dialogueData.quest != null)
        {
            string questID = dialogueData.quest.questID;
            if (!QuestController.Instance.IsQuestHandedIn(questID)) return false;
        }

        return true;
    }

    private void OnBecameVisible()
    {
        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
            ShowNPCInfo();
    }

    private void OnBecameInvisible()
    {
        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
            CharacterUIController.Instance?.Hide();
    }

    private void ShowNPCInfo()
    {
        CharacterUIController.Instance?.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);
    }

    void StartDialogue()
    {
        SyncQuestState(); // sudah diubah agar pakai currentQuest / currentDialogueData

        if (questState == QuestState.NotStarted) dialogueIndex = 0;
        else if (questState == QuestState.InProgress) dialogueIndex = (currentDialogueData != null) ? currentDialogueData.questInProgressIndex : 0;
        else if (questState == QuestState.Completed) dialogueIndex = (currentDialogueData != null) ? currentDialogueData.questCompletedIndex : 0;

        isDialogueActive = true;
        dialogueUI.SetCharacterInfo(currentDialogueData.npcName, currentDialogueData.npcPortrait); // <-- pakai currentDialogueData
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
        DebugLog($"Dialogue started with {npcName}, index {dialogueIndex}");
    }

    //baru
    private void SyncQuestState()
    {
        // Periksa currentQuest dulu (quest yang diberikan selama dialog), jika null gunakan currentDialogueData.quest
        Quest questToCheck = currentQuest != null ? currentQuest : (currentDialogueData != null ? currentDialogueData.quest : null);

        if (questToCheck == null)
        {
            questState = QuestState.NotStarted;
            return;
        }

        string questID = questToCheck.questID;

        if (QuestFlagManager.Instance.GetFlag($"quest_{questID}_completed")
            || QuestController.Instance.IsQuestCompleted(questID))
        {
            questState = QuestState.Completed;
        }
        else if (QuestController.Instance.IsQuestActive(questID))
        {
            questState = QuestState.InProgress;
        }
        else
        {
            questState = QuestState.NotStarted;
        }

    }

    //baru
    void NextLine()
    {
        dialogueUI.ClearChoices();

        // cek end dialogue
        if (currentDialogueData.endDialogueLines != null &&
            dialogueIndex < currentDialogueData.endDialogueLines.Length &&
            currentDialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        // cek choices
        if (currentDialogueData.choices != null)
        {
            foreach (DialogueChoice choice in currentDialogueData.choices)
            {
                if (choice.dialogueIndex == dialogueIndex)
                {
                    if ((choice.choices != null && choice.choices.Length > 0) ||
                        (choice.playerResponses != null && choice.playerResponses.Length > 0))
                    {
                        DisplayChoices(choice);
                        return;
                    }
                }
            }
        }

        dialogueIndex++;

        // ✅ Pakai currentDialogueData, bukan dialogueData inspector
        if (currentDialogueData.reInteractLines != null && dialogueIndex < currentDialogueData.reInteractLines.Length)
            DisplayCurrentLine();
        else if (currentDialogueData.dialogueLines != null && dialogueIndex < currentDialogueData.dialogueLines.Length)
            DisplayCurrentLine();
        else
            EndDialogue();
    }

    void DisplayCurrentLine()
    {
        if (dialogueData == null) return;

        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);

        //baru
        bool autoProgress = currentDialogueData.autoProgressLines != null 
            && currentDialogueData.autoProgressLines.Length > dialogueIndex 
            && currentDialogueData.autoProgressLines[dialogueIndex];
        AudioClip clipToPlay = currentDialogueData.voiceSound;
        float pitchToUse = currentDialogueData.voicePitch;

        //baru, disable re-interact voice fallback dulu
        // handle re-interact voice fallback juga pada currentDialogueData

        //// ✅ Re-interact voice fallback
        //if (hasFinishedDialogue && dialogueData.reInteractLines != null)
        //{
        //    if (dialogueData.reInteractVoiceSounds != null
        //        && dialogueIndex < dialogueData.reInteractVoiceSounds.Length
        //        && dialogueData.reInteractVoiceSounds[dialogueIndex] != null)
        //    {
        //        clipToPlay = dialogueData.reInteractVoiceSounds[dialogueIndex];
        //    }
        //    else
        //    {
        //        clipToPlay = dialogueData.voiceSound;
        //    }

        //    if (dialogueData.reInteractVoicePitch != null
        //        && dialogueIndex < dialogueData.reInteractVoicePitch.Length)
        //    {
        //        pitchToUse = dialogueData.reInteractVoicePitch[dialogueIndex];
        //    }
        //}

        string line = GetCurrentDialogueLine();
        if (string.IsNullOrEmpty(line))
        {
            Debug.LogWarning($"[NPC] dialogue line is null or empty for index {dialogueIndex} in {npcName}");
            EndDialogue(); // ✅ Kalau kosong, langsung close dialogue
            return;
        }

        currentLineCoroutine = StartCoroutine(TypeLine(
            line,
            currentDialogueData.npcName,
            currentDialogueData.npcPortrait,
            clipToPlay,
            pitchToUse,
            autoProgress
        ));
    }

    //baru
    string GetCurrentDialogueLine()
    {
        if (currentDialogueData == null) return "";

        if (hasFinishedDialogue && currentDialogueData.reInteractLines != null && dialogueIndex < currentDialogueData.reInteractLines.Length)
            return currentDialogueData.reInteractLines[dialogueIndex];

        if (currentDialogueData.dialogueLines != null && dialogueIndex < currentDialogueData.dialogueLines.Length)
            return currentDialogueData.dialogueLines[dialogueIndex];

        return "";
    }

    IEnumerator TypeLine(string line, string charName, Sprite portrait, AudioClip voice, float pitch, bool autoProgress)
    {
        isTyping = true;
        waitingForPlayerInput = false;
        dialogueUI.SetCharacterInfo(charName, portrait);
        dialogueUI.SetDialogueText("");

        foreach (char c in line)
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text + c);
            if (voice != null) SoundEffectManager.PlayVoice(voice, pitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if (autoProgress)
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
        else if (charName != "Bayu") // NPC line, tunggu E
        {
            waitingForPlayerInput = true;
            DebugLog($"Waiting for player input on Line {dialogueIndex}");
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        bool hasChoices = choice.choices != null && choice.choices.Length > 0;
        bool hasPlayerResponses = choice.playerResponses != null && choice.playerResponses.Length > 0;

        if (hasChoices)
        {
            // === Normal branching choices pakai button ===
            for (int i = 0; i < choice.choices.Length; i++)
            {
                int nextIndex = choice.nextDialogueIndexes[i];
                bool givesQuest = choice.givesQuest[i];
                Quest selectedQuest = (choice.questPerChoice != null && i < choice.questPerChoice.Length) ? choice.questPerChoice[i] : null;
                string choiceText = choice.choices[i];

                dialogueUI.CreateChoiceButton(
                    choiceText,
                    () => ChoiceOption(nextIndex, givesQuest, selectedQuest)
                );
            }
        }
        else if (hasPlayerResponses)
        {
            // === Sequential player responses ===
            StartCoroutine(PlaySequentialResponses(choice.playerResponses));
        }

        DebugLog($"Choices/Responses handled for dialogue index {dialogueIndex}");
    }

    IEnumerator PlaySequentialResponses(string[] responses)
    {
        foreach (string response in responses)
        {
            if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
            yield return StartCoroutine(PlayerResponseRoutine(response));
        }

        // Setelah semua response selesai, lanjut NPC line berikutnya
        dialogueIndex++;
        DisplayCurrentLine();
    }

    //baru
    void ChoiceOption(int nextIndex, bool givesQuest, Quest quest)
    {
        // simpan ke currentQuest supaya SyncQuestState / StartDialogue tahu quest mana yang sedang relevan
        currentQuest = givesQuest && quest != null ? quest : null;

        if (givesQuest && quest != null)
            QuestController.Instance.AcceptQuest(quest);

        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }
    IEnumerator PlayerResponseRoutine(string response)
    {
        waitingForPlayerInput = true;

        string fullText = response;
        dialogueUI.SetCharacterInfo("Bayu", DialogueController.Instance.playerPortrait);
        dialogueUI.SetDialogueText("");

        isTyping = true;
        foreach (char c in fullText)
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text + c);
            if (DialogueController.Instance.playerVoiceClip != null)
                SoundEffectManager.PlayVoice(DialogueController.Instance.playerVoiceClip, 1f);

            // ✅ Revisi: kalau E ditekan di tengah typing → langsung tampilkan full text
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                dialogueUI.SetDialogueText(fullText);
                yield return null; // ✅ cegah E yang sama langsung skip ke next response
                break;
            }

            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        // ✅ setelah teks selesai muncul, tunggu E baru untuk lanjut
        while (!Keyboard.current.eKey.wasPressedThisFrame)
            yield return null;

        waitingForPlayerInput = false;

        DebugLog($"Player response finished");
    }

    //baru
    public void EndDialogue()
    {
        hasFinishedDialogue = true;

        // Tentukan quest yang relevan — prioritas ke currentQuest lalu currentDialogueData.quest
        Quest endedQuest = currentQuest != null ? currentQuest : (currentDialogueData != null ? currentDialogueData.quest : null);

        if (questState == QuestState.Completed && endedQuest != null && !QuestController.Instance.IsQuestHandedIn(endedQuest.questID))
        {
            HandleQuestCompletion(endedQuest);
        }

        QuestEvents.OnNPCTalked?.Invoke(npcName);

        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);

        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);

        Debug.Log($"[NPC] Player selesai bicara dengan {gameObject.name}, kirim event OnNPCTalked");
        QuestEvents.OnNPCTalked?.Invoke(gameObject.name);

        // AFTER_END_DIALOGUE: trigger questOnDialogueComplete menggunakan currentDialogueData (dialogue yang benar-benar dimainkan)
        if (currentDialogueData != null && currentDialogueData.questOnDialogueComplete != null)
        {
            if (currentDialogueData.dialogueEndIndex == -1 || dialogueIndex == currentDialogueData.dialogueEndIndex)
            {
                QuestController.Instance.AcceptQuest(currentDialogueData.questOnDialogueComplete);
                Debug.Log($"[NPC] Quest {currentDialogueData.questOnDialogueComplete.questID} diberikan setelah dialog selesai");
            }
        }

        // Trigger event dengan dialogue yang benar-benar dimainkan
        DialogueController.TriggerDialogueEnded(currentDialogueData);

        // Reset sementara state runtime agar next interaction start dari data inspector lagi
        currentDialogueData = dialogueData;
        currentQuest = null;

    }
    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
        DebugLog($"Quest {quest.questID} handed in and reward given");
    }
}


