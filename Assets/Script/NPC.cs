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
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive, waitingForPlayerInput;
    public NPCDialogue defaultDialogue; // assign di inspector

    [Header("Debug Settings")]
    public bool enableDebug = true; // Toggle debug di Inspector

    private enum QuestState { NotStarted, InProgress, Completed }
    private QuestState questState = QuestState.NotStarted;

    private Quest currentQuest;
    private DialogueController dialogueController;



    private Coroutine currentLineCoroutine;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
        dialogueController = DialogueController.Instance;


        dialogueUI.OnDialogueEnd += HandleDialogueEnd; // <<--- BARU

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

        NPCDialogue activeDialogue = GetActiveDialogue();
        if (activeDialogue == null)
        {
            Debug.Log($"[NPC] {npcName}: tidak ada dialogue yang bisa ditampilkan");
            return;
        }

        dialogueData = activeDialogue; // pakai hasil validasi dari GetActiveDialogue()

        // ✅ Show NPC UI kalau mode OnInteract
        if (dialogueData.displayMode == CharacterUIDisplayMode.OnInteract)
            CharacterUIController.Instance?.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);

        if (!isDialogueActive)
        {
            StartDialogue();

            // ✅ Set flag saat mulai dialog (jika ada)
            if (dialogueData.setFlagOnStart != null)
            {
                QuestFlagManager.Instance.SetFlag(dialogueData.setFlagOnStart.flagID, dialogueData.setFlagValue);
            }
        }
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
        // Jika dialogue sudah selesai untuk quest ini
        if (currentQuest != null && dialogueData.completedDialogueFlags.ContainsKey(currentQuest.questID))
        {
            dialogueController.npcDialogue = dialogueData; // pastikan data ter-set
            dialogueController.StartDialogue();

        }
        else
        {
            dialogueController.npcDialogue = dialogueData; // pastikan data ter-set
            dialogueController.StartDialogue();

        }

    }

    private NPCDialogue GetActiveDialogue()
    {
        NPCDialogue activeDialogue = dialogueData;

        // ✅ 1. Cek quest requirement
        if (dialogueData != null && dialogueData.requiredQuest != null)
        {
            string reqQuestID = dialogueData.requiredQuest.questID;

            bool questOk = dialogueData.requireQuestCompleted
                ? QuestController.Instance.IsQuestCompleted(reqQuestID)
                : QuestController.Instance.IsQuestActive(reqQuestID);

            if (!questOk)
            {
                Debug.Log($"[NPC] {npcName}: quest requirement gagal → fallback default");
                if (defaultDialogue != null) return defaultDialogue;
                else return null;
            }
        }

        // ✅ 2. Cek status quest utama NPC ini
        if (dialogueData != null && dialogueData.quest != null)
        {
            string questID = dialogueData.quest.questID;

            if (QuestController.Instance.IsQuestActive(questID))
            {
                // Quest sedang berlangsung
                if (dialogueData.questInProgressIndex >= 0 &&
                    dialogueData.questInProgressIndex < dialogueData.dialogueLines.Length)
                {
                    dialogueIndex = dialogueData.questInProgressIndex;
                }
            }
            else if (QuestController.Instance.IsQuestCompleted(questID) ||
                     QuestController.Instance.IsQuestHandedIn(questID))
            {
                // Quest sudah selesai
                if (dialogueData.questCompletedIndex >= 0 &&
                    dialogueData.questCompletedIndex < dialogueData.dialogueLines.Length)
                {
                    dialogueIndex = dialogueData.questCompletedIndex;
                }
            }
        }

        // ✅ 3. Cek flag requirement
        if (dialogueData != null && dialogueData.requiredFlag != null)
        {
            bool flagOk = QuestFlagManager.Instance.GetFlag(dialogueData.requiredFlag.flagID) == dialogueData.requiredFlagValue;

            if (!flagOk)
            {
                Debug.Log($"[NPC] {npcName}: flag requirement gagal → fallback default");
                if (defaultDialogue != null) return defaultDialogue;
                else return null;
            }
        }

        return activeDialogue;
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
        SyncQuestState();
        

        if (questState == QuestState.NotStarted) dialogueIndex = 0;
        else if (questState == QuestState.InProgress) dialogueIndex = dialogueData.questInProgressIndex;
        else if (questState == QuestState.Completed) dialogueIndex = dialogueData.questCompletedIndex;

        isDialogueActive = true;
        dialogueUI.SetCharacterInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
        DebugLog($"Dialogue started with {npcName}, index {dialogueIndex}");
    }

    private void SyncQuestState()
    {
        if (dialogueData.quest == null)
        {
            questState = QuestState.NotStarted;
            return;
        }

        string questID = dialogueData.quest.questID;

        //// 🔹 Prioritas cek flag

        // ✅ Cek apakah quest sudah diserahkan (handed-in)
        //if (QuestFlagManager.Instance.GetFlag($"quest_{questID}_completed"))
        if (QuestController.Instance.IsQuestHandedIn(questID))
        {
            questState = QuestState.Completed;
        }
        else if (QuestController.Instance.IsQuestCompleted(questID))
        {
            questState = QuestState.Completed; // ✅ Tambahkan baris ini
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

    void NextLine()
    {
        dialogueUI.ClearChoices();

        // cek end dialogue
        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        // cek choices
        foreach (DialogueChoice choice in dialogueData.choices)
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

        dialogueIndex++;
        if (dialogueIndex < dialogueData.dialogueLines.Length)
            DisplayCurrentLine();
        else
            EndDialogue();
    }

    void DisplayCurrentLine()
    {
        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
        bool autoProgress = dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex];
        currentLineCoroutine = StartCoroutine(TypeLine(
            GetCurrentDialogueLine(),
            dialogueData.npcName,
            dialogueData.npcPortrait,
            dialogueData.voiceSound,
            dialogueData.voicePitch,
            autoProgress
        ));

        DebugLog($"Displaying Line {dialogueIndex}, AutoProgress: {autoProgress}");
    }

    string GetCurrentDialogueLine()
    {
        if (dialogueIndex >= 0 && dialogueIndex < dialogueData.dialogueLines.Length)
            return dialogueData.dialogueLines[dialogueIndex];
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

    void ChoiceOption(int nextIndex, bool givesQuest, Quest quest)
    {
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

    public void EndDialogue()
    {

        if (questState == QuestState.Completed && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID))
            HandleQuestCompletion(dialogueData.quest);

        QuestEvents.OnNPCTalked?.Invoke(npcName);

        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);

        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);

        Debug.Log($"[NPC] Player selesai bicara dengan {gameObject.name}, kirim event OnNPCTalked");
        QuestEvents.OnNPCTalked?.Invoke(gameObject.name);

        //baru
        DialogueController.TriggerDialogueEnded(dialogueData, dialogueIndex);


    }

    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
        DebugLog($"Quest {quest.questID} handed in and reward given");
    }

    private void HandleDialogueEnd()
    {
        if (dialogueData.hasQuest)
        {
            string questID = dialogueData.quest.questID;

            if (!QuestController.Instance.IsQuestActive(questID) &&
                !QuestController.Instance.IsQuestCompleted(questID) &&
                !QuestController.Instance.IsQuestHandedIn(questID))
            {
                QuestController.Instance.AcceptQuest(dialogueData.quest);
                Debug.Log($"Quest {dialogueData.quest.questName} dimulai!");
            }
        }
    }
}


