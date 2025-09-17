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

    [Header("Debug Settings")]
    public bool enableDebug = true; // Toggle debug di Inspector

    private enum QuestState { NotStarted, InProgress, Completed }
    private QuestState questState = QuestState.NotStarted;

    private Coroutine currentLineCoroutine;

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
        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnInteract)
            CharacterUIController.Instance?.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);

        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
            return;

        if (!isDialogueActive)
        {
            StartDialogue();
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
        if (dialogueData.quest == null) return;

        string questID = dialogueData.quest.questID;
        if (QuestController.Instance.IsQuestCompleted(questID) || QuestController.Instance.IsQuestHandedIn(questID))
            questState = QuestState.Completed;
        else if (QuestController.Instance.IsQuestActive(questID))
            questState = QuestState.InProgress;
        else
            questState = QuestState.NotStarted;

        DebugLog($"Quest State synced: {questState}");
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

        int len = hasChoices ? choice.choices.Length : (hasPlayerResponses ? choice.playerResponses.Length : 0);

        for (int i = 0; i < len; i++)
        {
            int nextIndex = hasChoices ? choice.nextDialogueIndexes[i] : dialogueIndex + 1;
            bool givesQuest = hasChoices ? choice.givesQuest[i] : false;
            Quest selectedQuest = hasChoices && choice.questPerChoice != null && i < choice.questPerChoice.Length ? choice.questPerChoice[i] : null;
            string playerResponse = hasPlayerResponses ? choice.playerResponses[i] : null;

            string buttonText = hasChoices ? choice.choices[i] : "(jawab)"; // Default player response

            dialogueUI.CreateChoiceButton(
                buttonText,
                () => ChoiceOption(nextIndex, givesQuest, selectedQuest, playerResponse),
                playerResponse
            );
        }

        DebugLog($"Choices displayed for dialogue index {dialogueIndex}");
    }

    void ChoiceOption(int nextIndex, bool givesQuest, Quest quest, string playerResponse = null)
    {
        if (givesQuest && quest != null)
            QuestController.Instance.AcceptQuest(quest);

        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();

        if (!string.IsNullOrEmpty(playerResponse))
        {
            if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
            currentLineCoroutine = StartCoroutine(PlayerResponseRoutine(playerResponse));
        }
        else
        {
            DisplayCurrentLine();
        }
    }

    IEnumerator PlayerResponseRoutine(string response)
    {
        waitingForPlayerInput = true;

        yield return StartCoroutine(dialogueUI.TypeLineForCharacter(
            "Bayu",
            DialogueController.Instance.playerPortrait,
            response,
            DialogueController.Instance.playerVoiceClip,
            1f,
            dialogueData.typingSpeed
        ));

        isTyping = false;

        // tunggu E dari player
        while (!Keyboard.current.eKey.wasPressedThisFrame) yield return null;

        waitingForPlayerInput = false;
        DisplayCurrentLine();
        DebugLog($"Player response completed, continue dialogue index {dialogueIndex}");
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

        // ✅ Trigger event quest untuk objective "TalkNPC"
        Debug.Log($"[NPC] Player selesai bicara dengan {gameObject.name}, kirim event OnNPCTalked");
        QuestEvents.OnNPCTalked?.Invoke(gameObject.name);

        // Kalau NPC ini juga ngasih quest baru (kayak sebelumnya)
        if (dialogueData != null && dialogueData.quest != null)
        {
            // Aktifkan quest kalau belum ada
            QuestController.Instance.AcceptQuest(dialogueData.quest);
        }
    }

    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
        DebugLog($"Quest {quest.questID} handed in and reward given");
    }
}


//using UnityEngine;
//using System.Collections;
//using TMPro;
//using UnityEngine.UI;

//public class NPC : MonoBehaviour, IInteractable
//{
//    [Header("NPC Display Settings")]
//    public string npcName = "Default Name";
//    public Sprite npcPortrait;

//    [Header("Dialogue & Quest")]
//    public NPCDialogue dialogueData;
//    private DialogueController dialogueUI;
//    private int dialogueIndex;
//    private bool isTyping, isDialogueActive;

//    private enum QuestState { NotStarted, InProgress, Completed }
//    private QuestState questState = QuestState.NotStarted;

//    private Coroutine currentLineCoroutine; // 🔹 baru: simpan coroutine aktif

//    private void Start()
//    {
//        dialogueUI = DialogueController.Instance;

//        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
//        {
//            CharacterUIController.Instance.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);
//        }
//    }

//    public bool CanInteract() => !isDialogueActive;

//    public void Interact()
//    {
//        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnInteract)
//            CharacterUIController.Instance?.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);

//        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
//            return;

//        if (!isDialogueActive)
//            StartDialogue();
//        else
//            NextLine();
//    }

//    private void OnBecameVisible()
//    {
//        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
//            ShowNPCInfo();
//    }

//    private void OnBecameInvisible()
//    {
//        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
//            CharacterUIController.Instance?.Hide();
//    }

//    private void ShowNPCInfo()
//    {
//        CharacterUIController.Instance?.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);
//    }

//    void StartDialogue()
//    {
//        SyncQuestState();

//        if (questState == QuestState.NotStarted) dialogueIndex = 0;
//        else if (questState == QuestState.InProgress) dialogueIndex = dialogueData.questInProgressIndex;
//        else if (questState == QuestState.Completed) dialogueIndex = dialogueData.questCompletedIndex;

//        isDialogueActive = true;
//        dialogueUI.SetCharacterInfo(dialogueData.npcName, dialogueData.npcPortrait);
//        dialogueUI.ShowDialogueUI(true);
//        PauseController.SetPause(true);

//        DisplayCurrentLine();
//    }

//    private void SyncQuestState()
//    {
//        if (dialogueData.quest == null) return;

//        string questID = dialogueData.quest.questID;
//        if (QuestController.Instance.IsQuestCompleted(questID) || QuestController.Instance.IsQuestHandedIn(questID))
//            questState = QuestState.Completed;
//        else if (QuestController.Instance.IsQuestActive(questID))
//            questState = QuestState.InProgress;
//        else
//            questState = QuestState.NotStarted;
//    }

//    void NextLine()
//    {
//        if (isTyping)
//        {
//            // jika sedang typing, langsung tampilkan full line
//            if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
//            dialogueUI.SetDialogueText(GetCurrentDialogueLine());
//            isTyping = false;
//        }

//        dialogueUI.ClearChoices();

//        // cek end dialogue
//        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
//        {
//            EndDialogue();
//            return;
//        }

//        // cek choices
//        foreach (DialogueChoice choice in dialogueData.choices)
//        {
//            if (choice.dialogueIndex == dialogueIndex)
//            {
//                if ((choice.choices != null && choice.choices.Length > 0) ||
//                    (choice.playerResponses != null && choice.playerResponses.Length > 0))
//                {
//                    DisplayChoices(choice);
//                    return;
//                }
//            }
//        }

//        dialogueIndex++;
//        if (dialogueIndex < dialogueData.dialogueLines.Length)
//            DisplayCurrentLine();
//        else
//            EndDialogue();
//    }

//    void DisplayCurrentLine()
//    {
//        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
//        currentLineCoroutine = StartCoroutine(TypeLine(GetCurrentDialogueLine(), dialogueData.npcName, dialogueData.npcPortrait, dialogueData.voiceSound, dialogueData.voicePitch));
//    }

//    string GetCurrentDialogueLine()
//    {
//        if (dialogueIndex >= 0 && dialogueIndex < dialogueData.dialogueLines.Length)
//            return dialogueData.dialogueLines[dialogueIndex];
//        return "";
//    }

//    IEnumerator TypeLine(string line, string charName, Sprite portrait, AudioClip voice, float pitch)
//    {
//        isTyping = true;
//        dialogueUI.SetCharacterInfo(charName, portrait);
//        dialogueUI.SetDialogueText("");

//        foreach (char c in line)
//        {
//            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text + c);
//            if (voice != null) SoundEffectManager.PlayVoice(voice, pitch);
//            yield return new WaitForSeconds(dialogueData.typingSpeed);
//        }

//        isTyping = false;

//        // auto progress
//        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
//        {
//            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
//            NextLine();
//        }
//    }

//    void DisplayChoices(DialogueChoice choice)
//    {
//        bool hasChoices = choice.choices != null && choice.choices.Length > 0;
//        bool hasPlayerResponses = choice.playerResponses != null && choice.playerResponses.Length > 0;

//        int len = hasChoices ? choice.choices.Length : (hasPlayerResponses ? choice.playerResponses.Length : 0);

//        for (int i = 0; i < len; i++)
//        {
//            int nextIndex = hasChoices ? choice.nextDialogueIndexes[i] : dialogueIndex + 1;
//            bool givesQuest = hasChoices ? choice.givesQuest[i] : false;
//            Quest selectedQuest = hasChoices && choice.questPerChoice != null && i < choice.questPerChoice.Length ? choice.questPerChoice[i] : null;
//            string playerResponse = hasPlayerResponses ? choice.playerResponses[i] : null;

//            dialogueUI.CreateChoiceButton(
//                hasChoices ? choice.choices[i] : "...",
//                () => ChoiceOption(nextIndex, givesQuest, selectedQuest, playerResponse),
//                playerResponse
//            );
//        }
//    }

//    void ChoiceOption(int nextIndex, bool givesQuest, Quest quest, string playerResponse = null)
//    {
//        if (givesQuest && quest != null)
//            QuestController.Instance.AcceptQuest(quest);

//        dialogueIndex = nextIndex;
//        dialogueUI.ClearChoices();

//        if (!string.IsNullOrEmpty(playerResponse))
//        {
//            if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);
//            currentLineCoroutine = StartCoroutine(PlayerResponseRoutine(playerResponse));
//        }
//        else
//        {
//            DisplayCurrentLine();
//        }
//    }

//    IEnumerator PlayerResponseRoutine(string response)
//    {
//        yield return StartCoroutine(dialogueUI.TypeLineForCharacter(
//            "Bayu",
//            DialogueController.Instance.playerPortrait,
//            response,
//            DialogueController.Instance.playerVoiceClip,
//            1f,
//            dialogueData.typingSpeed
//        ));

//        DisplayCurrentLine();
//    }

//    public void EndDialogue()
//    {
//        if (questState == QuestState.Completed && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID))
//            HandleQuestCompletion(dialogueData.quest);

//        QuestEvents.OnNPCTalked?.Invoke(npcName);

//        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);

//        isDialogueActive = false;
//        dialogueUI.SetDialogueText("");
//        dialogueUI.ShowDialogueUI(false);
//        PauseController.SetPause(false);
//    }

//    void HandleQuestCompletion(Quest quest)
//    {
//        RewardsController.Instance.GiveQuestReward(quest);
//        QuestController.Instance.HandInQuest(quest.questID);
//    }
//}

