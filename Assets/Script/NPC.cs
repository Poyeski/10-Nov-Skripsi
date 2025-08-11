using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class NPC : MonoBehaviour, IInteractable
{
    [Header("NPC Display Settings")]
    public string npcName = "Default Name";
    public Sprite npcPortrait;


    [Header("Dialogue & Quest")]
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive;


    private enum QuestState { NotStarted, InProgress, Completed }
    private QuestState questState = QuestState.NotStarted;


    private void Start()
    {
        dialogueUI = DialogueController.Instance;

        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
        {
            CharacterUIController.Instance.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);
        }

    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnInteract)
        {
            CharacterUIController.Instance?.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData); 
        }

        // Jalankan dialog & quest seperti biasa
        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
            return;

        if (!isDialogueActive)
            StartDialogue();
        else
            NextLine();
    }

    private void OnBecameVisible()
    {
        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
        {
            ShowNPCInfo();
        }
    }

    private void OnBecameInvisible()
    {
        if (dialogueData != null && dialogueData.displayMode == CharacterUIDisplayMode.OnVisible)
        {
            CharacterUIController charUI = FindObjectOfType<CharacterUIController>();
            if (charUI != null) charUI.Hide();
        }
    }

    private void ShowNPCInfo()
    {
        CharacterUIController charUI = FindObjectOfType<CharacterUIController>();
        if (charUI != null)
        {
            charUI.ShowNPC(dialogueData.npcName, dialogueData.npcPortrait, dialogueData);

        }
    }

    // ———————————————————————
    // RUTIN DIALOG & QUEST (sama seperti versi sebelumnya)
    // ———————————————————————

    void StartDialogue()
    {
        SyncQuestState();

        if (questState == QuestState.NotStarted) dialogueIndex = 0;
        else if (questState == QuestState.InProgress) dialogueIndex = dialogueData.questInProgressIndex;
        else if (questState == QuestState.Completed) dialogueIndex = dialogueData.questCompletedIndex;

        isDialogueActive = true;
        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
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
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }

        dialogueUI.ClearChoices();

        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        foreach (DialogueChoice choice in dialogueData.choices)
        {
            if (choice.dialogueIndex == dialogueIndex)
            {
                foreach (string c in choice.choices)
                {
                    DisplayChoices(choice);
                    return;
                }
            }
        }

        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    // … di dalam class NPC …

    void DisplayChoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            // ambil quest khusus per pilihan
            Quest selectedQuest = (choice.questPerChoice != null && i < choice.questPerChoice.Length)
                ? choice.questPerChoice[i]
                : null;

            // cek syarat quest sebelumnya
            string requiredQuestID = (choice.requiredQuestIDPerChoice != null && i < choice.requiredQuestIDPerChoice.Length)
                ? choice.requiredQuestIDPerChoice[i]
                : "";

            bool show = string.IsNullOrEmpty(requiredQuestID)
                || QuestController.Instance.IsQuestCompleted(requiredQuestID)
                || QuestController.Instance.IsQuestHandedIn(requiredQuestID);

            if (show)
            {
                int nextIndex = choice.nextDialogueIndexes[i];
                bool givesQuest = choice.givesQuest[i];
                dialogueUI.CreateChoiceButton(choice.choices[i], () => ChoiceOption(nextIndex, givesQuest, selectedQuest));
            }
        }
    }

    /// <summary>
    /// Dipanggil ketika player memilih salah satu opsi.
    /// </summary>
    void ChoiceOption(int nextIndex, bool givesQuest, Quest quest)
    {
        // jika opsi ingin memberikan quest tertentu
        if (givesQuest && quest != null)
        {
            if (QuestController.Instance.CanAcceptQuest(quest))
            {
                QuestController.Instance.AcceptQuest(quest);
                questState = QuestState.InProgress;
            }
            else
            {
                Debug.Log("Tidak bisa ambil quest karena prerequisite belum selesai.");
            }
        }

        // pindah ke indeks dialog berikutnya
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }


    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        if (questState == QuestState.Completed && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID))
        {
            HandleQuestCompletion(dialogueData.quest);
        }

        // 🔹 Trigger event TalkNPC untuk quest objective
        QuestEvents.OnNPCTalked?.Invoke(npcName);

        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }

    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
    }
}
