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

    private Coroutine currentLineCoroutine;

    private bool hasFinishedDialogue = false;


    private void Start()
    {
        dialogueUI = DialogueController.Instance;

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

            if (hasFinishedDialogue && dialogueData.reInteractLines != null && dialogueData.reInteractLines.Length > 0)
            {
                dialogueIndex = 0;
                isDialogueActive = true;
                //StartDialogue(); // gunakan TypeLine dengan voice per line

                // Buat dummy dialogue untuk re-interact
                NPCDialogue reInteractDialogue = ScriptableObject.CreateInstance<NPCDialogue>();
                reInteractDialogue.npcName = dialogueData.npcName;
                reInteractDialogue.npcPortrait = dialogueData.npcPortrait;
                reInteractDialogue.dialogueLines = dialogueData.reInteractLines;
                reInteractDialogue.autoProgressLines = new bool[dialogueData.reInteractLines.Length];
                reInteractDialogue.endDialogueLines = new bool[dialogueData.reInteractLines.Length];
                reInteractDialogue.voiceSound = dialogueData.voiceSound;
                reInteractDialogue.voicePitch = dialogueData.voicePitch;
                reInteractDialogue.typingSpeed = dialogueData.typingSpeed;

                dialogueData = reInteractDialogue; // ganti sementara

                dialogueUI.SetCharacterInfo(dialogueData.npcName, dialogueData.npcPortrait);
                dialogueUI.ShowDialogueUI(true);
                PauseController.SetPause(true);

                StartDialogue(); // gunakan method ini agar suara dipakai
            }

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
    }

    private NPCDialogue GetActiveDialogue()
    {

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

    private bool CanUseReInteractLines()
    {
        // hanya bisa dipakai jika dialog selesai, reInteractLines tersedia, dan quest sudah handed-in
        if (!hasFinishedDialogue) return false;
        if (dialogueData.reInteractLines == null || dialogueData.reInteractLines.Length == 0) return false;
        if (dialogueData.quest != null && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID)) return false;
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

        // ✅ Prioritas cek flag + quest completed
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

    void NextLine()
    {
        dialogueUI.ClearChoices();

        // cek end dialogue
        if (dialogueData.endDialogueLines != null &&
            dialogueIndex < dialogueData.endDialogueLines.Length &&
            dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        // cek choices
        if (dialogueData.choices != null) // ✅ Cek null sebelum foreach
        {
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
        }

        dialogueIndex++;

        // ✅ Tampilkan re-interact line atau regular dialogue
        if (dialogueData.reInteractLines != null && dialogueIndex < dialogueData.reInteractLines.Length)
            DisplayCurrentLine();
        else if (dialogueData.dialogueLines != null && dialogueIndex < dialogueData.dialogueLines.Length)
            DisplayCurrentLine();
        else
            EndDialogue(); // ✅ Pastikan menutup dialogue walaupun hanya 1 line
    }
    void DisplayCurrentLine()
    {
        if (dialogueData == null) return;

        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);

        bool autoProgress = dialogueData.autoProgressLines != null
                            && dialogueData.autoProgressLines.Length > dialogueIndex
                            && dialogueData.autoProgressLines[dialogueIndex];

        AudioClip clipToPlay = dialogueData.voiceSound; // default
        float pitchToUse = dialogueData.voicePitch;

        // ✅ Re-interact voice fallback
        if (hasFinishedDialogue && dialogueData.reInteractLines != null)
        {
            if (dialogueData.reInteractVoiceSounds != null
                && dialogueIndex < dialogueData.reInteractVoiceSounds.Length
                && dialogueData.reInteractVoiceSounds[dialogueIndex] != null)
            {
                clipToPlay = dialogueData.reInteractVoiceSounds[dialogueIndex];
            }
            else
            {
                clipToPlay = dialogueData.voiceSound;
            }

            if (dialogueData.reInteractVoicePitch != null
                && dialogueIndex < dialogueData.reInteractVoicePitch.Length)
            {
                pitchToUse = dialogueData.reInteractVoicePitch[dialogueIndex];
            }
        }

        string line = GetCurrentDialogueLine();
        if (string.IsNullOrEmpty(line))
        {
            Debug.LogWarning($"[NPC] dialogue line is null or empty for index {dialogueIndex} in {npcName}");
            EndDialogue(); // ✅ Kalau kosong, langsung close dialogue
            return;
        }

        currentLineCoroutine = StartCoroutine(TypeLine(
            line,
            dialogueData.npcName,
            dialogueData.npcPortrait,
            clipToPlay,
            pitchToUse,
            autoProgress
        ));
    }



    string GetCurrentDialogueLine()
    {
        if (hasFinishedDialogue && dialogueData.reInteractLines != null && dialogueIndex < dialogueData.reInteractLines.Length)
            return dialogueData.reInteractLines[dialogueIndex];

        if (dialogueData.dialogueLines != null && dialogueIndex < dialogueData.dialogueLines.Length)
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
        hasFinishedDialogue = true; // ✅ tandai dialog sudah selesai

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

        // AFTER_END_DIALOGUE   
        // ✅ NEW: check quest trigger saat dialog selesai
        if (dialogueData.questOnDialogueComplete != null)
        {
            // Kalau dialogueEndIndex di-set, hanya jalankan kalau dialogIndex == dialogueEndIndex
            if (dialogueData.dialogueEndIndex == -1 || dialogueIndex == dialogueData.dialogueEndIndex)
            {
                QuestController.Instance.AcceptQuest(dialogueData.questOnDialogueComplete);
                Debug.Log($"[NPC] Quest {dialogueData.questOnDialogueComplete.questID} diberikan setelah dialog selesai");
            }
        }
        DialogueController.TriggerDialogueEnded(dialogueData);

    }
    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
        DebugLog($"Quest {quest.questID} handed in and reward given");
    }
}


