using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static NPCDialogue;

public class NPC : MonoBehaviour, IInteractable
{
    [Header("NPC Display Settings")]
    public string npcName = "Default Name";
    public Sprite npcPortrait;

    [Header("Character Intro UI")]
    public CharacterIntroData characterIntroData; // 🔹 NEW: drag & drop ScriptableObject
    public enum CharacterIntroTrigger
    {
        OnSceneStart,
        OnFirstInteract,
        AfterDialogueLine,
        AfterDialogueComplete
    }

    public CharacterIntroTrigger introTrigger = CharacterIntroTrigger.OnFirstInteract;
    public int triggerDialogueLine = 0; // pakai ini kalau triggerAfterDialogueLine
    private bool hasShownIntro = false; // supaya tidak muncul berkali-kali


    [Header("Dialogue & Quest")]
    //baru
    public NPCDialogue dialogueData;
    private NPCDialogue currentDialogueData;                     // ADDED: runtime dialogue pointer
    private DialogueController dialogueUI;
    private Quest currentQuest;                                  // ADDED: quest yang diberikan di runtime
    private bool isReInteract = false;         // FLAG: apakah sedang main Re-Interact Lines

    // Tambahkan field runtime untuk tracking cabang
    private Quest selectedBranchQuest = null;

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

        if (introTrigger == CharacterIntroTrigger.OnSceneStart && !hasShownIntro)
        {
            ShowCharacterIntro(); // 🔹 NEW: tampilkan intro karakter saat scene start
        }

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

        if (introTrigger == CharacterIntroTrigger.OnFirstInteract && !hasShownIntro)
        {
            ShowCharacterIntro(); // 🔹 NEW: tampilkan intro saat pertama kali interact
        }

        //lebih baru
        // revisi: dapatkan activeDialogue dulu
        NPCDialogue activeDialogue = GetActiveDialogue();
        if (activeDialogue == null)
        {
            if (CanUseReInteractLines())
            {
                SetupReInteractDialogue();
                return;
            }
            DebugLog("Tidak ada dialogue yang bisa ditampilkan");
            return;
        }
        currentDialogueData = activeDialogue;  // pakai activeDialogue sebagai current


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
                //NextLine();
                // REVISI: cek apakah line terakhir
                if (dialogueIndex >= currentDialogueData.dialogueLines.Length - 1)
                {
                    EndDialogue(); // trigger quest TalkNPC
                }
                else
                {
                    NextLine(); // lanjut ke line berikutnya
                }
            }
        }
    }

    //lebih baru
    //revisi: pisahkan fungsi setup re-interact dialogue
    private void SetupReInteractDialogue()
    {
       
        //lebih baru
        //revisi: cek null & length dulu
        if (dialogueData?.reInteractLines == null || dialogueData.reInteractLines.Length == 0) return;

        dialogueIndex = 0;
        isDialogueActive = true;
        isReInteract = true;

        NPCDialogue reInteractDialogue = ScriptableObject.CreateInstance<NPCDialogue>();
        reInteractDialogue.npcName = dialogueData.npcName;
        reInteractDialogue.npcPortrait = dialogueData.npcPortrait;
        reInteractDialogue.dialogueLines = dialogueData.reInteractLines;

        // inisialisasi autoProgress & endDialogue sesuai panjang reInteractLines
        reInteractDialogue.autoProgressLines = new bool[dialogueData.reInteractLines.Length];
        reInteractDialogue.endDialogueLines = new bool[dialogueData.reInteractLines.Length];

        // fallback voice & pitch
        reInteractDialogue.voiceSound = dialogueData.voiceSound;
        reInteractDialogue.voicePitch = dialogueData.voicePitch;
        reInteractDialogue.typingSpeed = dialogueData.typingSpeed;

        currentDialogueData = reInteractDialogue;

        dialogueUI.SetCharacterInfo(currentDialogueData.npcName, currentDialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        StartDialogue();
    }


    private NPCDialogue GetActiveDialogue()
    {
        //lebih baru
        //revisi: pisahkan fungsi setup re-interact dialogue
        if (CanUseReInteractLines())
            return CreateReInteractDialogue();

        NPCDialogue activeDialogue = dialogueData;

        Quest relevantQuest = currentQuest;
        if (relevantQuest != null && QuestController.Instance.IsQuestCompleted(relevantQuest.questID))
        {
            return activeDialogue;
        }
        // ✅ Periksa quest requirement
        if (dialogueData != null && dialogueData.requiredQuest != null)
        {
            string reqQuestID = dialogueData.requiredQuest.questID;
            bool questOk = false;

            switch (dialogueData.requirementMode)
            {
                case QuestRequirementMode.Active:
                    questOk = QuestController.Instance.IsQuestActive(reqQuestID);
                    break;

                case QuestRequirementMode.Completed:
                    questOk = QuestController.Instance.IsQuestHandedIn(reqQuestID);
                    break;

                case QuestRequirementMode.None:
                default:
                    questOk = true; // tidak ada syarat quest
                    break;
            }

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

    private NPCDialogue CreateReInteractDialogue()
    {
        NPCDialogue reInteractDialogue = ScriptableObject.CreateInstance<NPCDialogue>();
        reInteractDialogue.npcName = dialogueData.npcName;
        reInteractDialogue.npcPortrait = dialogueData.npcPortrait;
        reInteractDialogue.dialogueLines = dialogueData.reInteractLines;

        // inisialisasi array autoProgressLines dan endDialogueLines sesuai panjang reInteractLines
        reInteractDialogue.autoProgressLines = new bool[dialogueData.reInteractLines.Length];
        reInteractDialogue.endDialogueLines = new bool[dialogueData.reInteractLines.Length];

        // fallback voice & pitch
        reInteractDialogue.voiceSound = dialogueData.voiceSound;
        reInteractDialogue.voicePitch = dialogueData.voicePitch;
        reInteractDialogue.typingSpeed = dialogueData.typingSpeed;

        return reInteractDialogue;
    }

    private bool CanUseReInteractLines()
    {
        if (!hasFinishedDialogue) return false;
        if (dialogueData?.reInteractLines == null || dialogueData.reInteractLines.Length == 0) return false;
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

    private void SyncQuestState()
    {
        Quest questToCheck = currentQuest != null ? currentQuest : dialogueData.quest;

        // ⚠️ hanya pakai quest dari runtime choice, JANGAN fallback ke inspector

        if (questToCheck == null)
        {
            questState = QuestState.NotStarted;
            return;
        }

        string questID = questToCheck.questID;

        if (QuestController.Instance.IsQuestHandedIn(questToCheck.questID)
       || QuestController.Instance.IsQuestCompleted(questToCheck.questID))
            questState = QuestState.Completed;
        else if (QuestController.Instance.IsQuestActive(questToCheck.questID))
            questState = QuestState.InProgress;
        else
            questState = QuestState.NotStarted;

    }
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

        // Pilih line yang ditampilkan: Re-Interact vs Main dialogue
        if (isReInteract && dialogueIndex < currentDialogueData.dialogueLines.Length)
            DisplayCurrentLine();
        else if (!isReInteract && currentDialogueData.dialogueLines != null && dialogueIndex < currentDialogueData.dialogueLines.Length)
            DisplayCurrentLine();
        else
            EndDialogue();
    }

    void DisplayCurrentLine()
    {
        // 🔹 NEW: trigger intro setelah line tertentu
        if (introTrigger == CharacterIntroTrigger.AfterDialogueLine && !hasShownIntro)
        {
            if (dialogueIndex == triggerDialogueLine)
            {
                ShowCharacterIntro(); // 🔹 tampilkan intro sesuai line
            }
        }

        if (currentDialogueData == null || dialogueIndex >= currentDialogueData.dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        // hentikan coroutine sebelumnya
        if (currentLineCoroutine != null) StopCoroutine(currentLineCoroutine);

        // ambil line dan voice yang benar
        string line = currentDialogueData.dialogueLines[dialogueIndex];
        AudioClip clipToPlay = (currentDialogueData.voiceSound != null) ? currentDialogueData.voiceSound : null;
        float pitchToUse = currentDialogueData.voicePitch;

        bool autoProgress = currentDialogueData.autoProgressLines != null
                            && dialogueIndex < currentDialogueData.autoProgressLines.Length
                            && currentDialogueData.autoProgressLines[dialogueIndex];

        // handle re-interact voice fallback juga pada currentDialogueData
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

        DebugLog($"Menampilkan dialogue index {dialogueIndex}: {line}");
    }
    string GetCurrentDialogueLine()
    {

        if (currentDialogueData == null || currentDialogueData.dialogueLines == null)
            return "";

        if (dialogueIndex >= currentDialogueData.dialogueLines.Length)
            return "";

        return currentDialogueData.dialogueLines[dialogueIndex];
    }

    IEnumerator TypeLine(string line, string charName, Sprite portrait, AudioClip voice, float pitch, bool autoProgress)
    {

        //versi baru dengan fitur skip typing
        isTyping = true;
        waitingForPlayerInput = false;

        dialogueUI.SetCharacterInfo(charName, portrait);
        dialogueUI.SetDialogueText("");

        foreach (char c in line)
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text + c);
            if (voice != null)
                SoundEffectManager.PlayVoice(voice, pitch);

            // delay per karakter sesuai currentDialogueData
            yield return new WaitForSeconds(currentDialogueData.typingSpeed);
        }

        isTyping = false;

        if (autoProgress)
        {
            yield return new WaitForSeconds(currentDialogueData.autoProgressDelay);
            NextLine();
        }
        else if (charName != "Bayu") // NPC line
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


                // 🔹 NEW: cek requirement sebelum bikin tombol
                // ✅ SESUDAH: pakai index
                if (IsChoiceAvailable(choice, i)) // 🔹 REVISI di sini
                {
                    dialogueUI.CreateChoiceButton(
                        choiceText,
                        () => ChoiceOption(nextIndex, givesQuest, selectedQuest)
                    );
                }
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
        {
            currentQuest = quest;                     // simpan quest runtime
            selectedBranchQuest = quest; // 🔹 Simpan cabang yang dipilih
            QuestController.Instance.AcceptQuest(quest);
            DebugLog($"Quest {quest.questID} diterima dari pilihan dialogue");
        }
        else
        {
            currentQuest = null;                      // jika tidak memberi quest, hapus currentQuest
        }

        dialogueIndex = nextIndex;                    // lompat ke dialogue index berikutnya
        dialogueUI.ClearChoices();                    // clear UI choices

        // tampilkan line berikutnya menggunakan currentDialogueData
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
        // 🔹 NEW: tampilkan intro setelah dialog selesai
        if (introTrigger == CharacterIntroTrigger.AfterDialogueComplete && !hasShownIntro)
        {
            ShowCharacterIntro();
        }

        // Hanya set main dialogue sebagai finished
        if (!isReInteract) hasFinishedDialogue = true;

        // Trigger quest on dialogue complete jika end index tercapai
        if (!isReInteract && currentDialogueData?.questOnDialogueComplete != null)
        {
            if (currentDialogueData.dialogueEndIndex != -1 && dialogueIndex == currentDialogueData.dialogueEndIndex)
            {
                QuestController.Instance.AcceptQuest(currentDialogueData.questOnDialogueComplete);
                Debug.Log($"[NPC] Quest {currentDialogueData.questOnDialogueComplete.questID} diberikan setelah END dialogue");
            }
        }

        // 🔹 REVISI: kirim ID questTalk yang sesuai, bukan npcName
        string talkID = currentDialogueData?.questTalkID ?? npcName; // ✅ kalau ada questTalkID pakai itu
        QuestEvents.OnNPCTalked?.Invoke(talkID);

        // Tentukan quest yang relevan
        Quest endedQuest = currentQuest ?? currentDialogueData?.quest;
        if (questState == QuestState.Completed && endedQuest != null && !QuestController.Instance.IsQuestHandedIn(endedQuest.questID))
        {
            HandleQuestCompletion(endedQuest);
        }

        QuestEvents.OnNPCTalked?.Invoke(npcName);

        // Hentikan coroutine jika masih berjalan
        if (currentLineCoroutine != null)
        {
            StopCoroutine(currentLineCoroutine);
            currentLineCoroutine = null;
        }

        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);

        // Reset Re-Interact flag
        isReInteract = false;

        // Trigger event selesai dialog
        DialogueController.TriggerDialogueEnded(currentDialogueData);

        DebugLog($"Player selesai bicara dengan {gameObject.name}");
    }
    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        // 🔹 Pass cabang dipilih ke CompleteQuest biar cancel otomatis
        QuestController.Instance.CompleteQuest(quest, selectedBranchQuest);
        QuestController.Instance.HandInQuest(quest.questID);
        DebugLog($"Quest {quest.questID} handed in and reward given");
    }

    // 🔹 NEW: cek apakah sebuah pilihan valid
    // 🔹 REVISI: tambah parameter int choiceIndex, cek requirement per-choice bukan global
    private bool IsChoiceAvailable(DialogueChoice choice, int choiceIndex)
    {
        // ✅ Kalau requiredQuests null atau index melebihi array → tidak ada syarat, selalu true
        if (choice.requiredQuests == null || choiceIndex >= choice.requiredQuests.Length)
            return true;

        var req = choice.requiredQuests[choiceIndex];
        if (req == null || req.requiredQuest == null)
            return true; // ✅ kalau kosong/null, tetap true

        bool valid = false;

        if (req.requirementType == QuestRequirementType.Active)
        {
            valid = QuestController.Instance.IsQuestActive(req.requiredQuest.questID);
        }
        else if (req.requirementType == QuestRequirementType.Completed)
        {
            valid = QuestController.Instance.IsQuestHandedIn(req.requiredQuest.questID);
        }

        return valid;
    }

    // 🔹 NEW: fungsi untuk menampilkan Character Intro UI
    private void ShowCharacterIntro()
    {
        if (characterIntroData == null || CharacterIntroUI.Instance == null) return;

        hasShownIntro = true; // supaya tidak muncul berkali-kali

        CharacterIntroUI.Instance.ShowIntro(characterIntroData);
        DebugLog($"Character intro shown: {characterIntroData.title}");
    }


}