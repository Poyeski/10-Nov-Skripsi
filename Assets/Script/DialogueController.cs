
// Tambah di atas class:
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogueController : MonoBehaviour
{

    // Tambah di dalam DialogueController class:
    public static event Action<NPCDialogue, int> OnDialogueEnded;

    public static DialogueController Instance { get; private set; } // Singleton instance for easy access
    
    public GameObject dialoguePanel;// Reference to the UI panel that displays dialogue
    public TMP_Text dialogueText, nameText; //
    public Image portraitImage; // Reference to the UI image for the NPC portrait
    public Transform choicesContainer; // Container for dialogue choices
    public GameObject choiceButtonPrefab; // Prefab for choice buttons

    // Tambahan baru di atas class
    public event System.Action OnDialogueEnd;

    [Header("Player Settings")]
    public Sprite playerPortrait;
    public AudioClip playerVoiceClip;

    public NPCDialogue npcDialogue;
    private Quest currentQuest;
    public int currentDialogueIndex; // simpan index aktif

    //
    void Awake()
    {
        if(Instance == null) Instance = this; // Initialize the singleton instance
        else Destroy(gameObject); // Ensure only one instance exists
    }

    public void ShowDialogueUI(bool show)
    {
        dialoguePanel.SetActive(show); // Show or hide the dialogue panel
       
    }

    // Baru
    public void SetCharacterInfo(string charName, Sprite portrait)
    {
        nameText.text = charName;
        portraitImage.sprite = portrait;
    }

    public void SetDialogueText(string text)
    {
        dialogueText.text = text; // Set the dialogue text in the UI
    }
    public void ClearChoices()
    {
        foreach (Transform child in choicesContainer) // Clear all existing choice buttons
        {
            Destroy(child.gameObject); // Destroy each choice button
        }
    }
    public GameObject CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick, string playerResponse = null)
    {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choicesContainer);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;

        choiceButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            onClick?.Invoke();
            // ✨ Player response tidak lagi dijalankan di sini, cukup di NPC.cs
        });

        return choiceButton;
    }
    public IEnumerator TypeLineForCharacter(string charName, Sprite portrait, string text, AudioClip voice, float pitch, float typingSpeed)
    {
        SetCharacterInfo(charName, portrait);
        dialogueText.text = "";
        foreach (char c in text)
        {
            dialogueText.text += c;
            if (voice != null) SoundEffectManager.PlayVoice(voice, pitch);
            yield return new WaitForSeconds(typingSpeed);
        }
    }
    //public static void TriggerDialogueEnded(NPCDialogue dialogue)
    //{
    //    OnDialogueEnded?.Invoke(dialogue);
    //}
    //public static void TriggerDialogueEnded(NPCDialogue dialogue, int lastIndex)
    //{
    //    Debug.Log($"[DialogueController] Dialogue ended for {dialogue?.npcName}, last index {lastIndex}");
    //    OnDialogueEnded?.Invoke(dialogue, lastIndex);
    //}
    // Di dalam fungsi yang menutup dialog (biasanya ExitDialogue atau EndDialogue)
    //public void EndDialogue()
    //{
    //    dialoguePanel.SetActive(false); // pakai dialoguePanel, bukan dialogueUI
    //    OnDialogueEnd?.Invoke();

    //    // Tandai dialogue quest selesai
    //    if (currentQuest != null)
    //    {
    //        if (!npcDialogue.completedDialogueFlags.ContainsKey(currentQuest.questID))
    //            npcDialogue.completedDialogueFlags[currentQuest.questID] = true;

    //        // Update index ke questCompletedIndex supaya next interaction tidak loncat
    //        npcDialogue.currentDialogueIndex = npcDialogue.questCompletedIndex;

    //        // Tangani follow-up quest secara dinamis
    //        foreach (var followUp in npcDialogue.followUpQuests)
    //        {
    //            if (followUp.quest != null && !QuestController.Instance.IsQuestActive(followUp.quest))
    //            {
    //                QuestController.Instance.AcceptQuest(followUp.quest);
    //                // Set trigger dialogue index untuk follow-up quest
    //                npcDialogue.currentDialogueIndex = followUp.triggerDialogueIndex;
    //            }
    //        }
    //    }

    //    // Reward logic tetap jalan tapi hanya sekali per quest
    //    GiveQuestRewardOnce(currentQuest);
    //}

    //baru
    public void StartDialogue()
    {
        if (npcDialogue == null) return;

        currentDialogueIndex = npcDialogue.currentDialogueIndex;
        dialoguePanel.SetActive(true);
        SetCharacterInfo(npcDialogue.npcName, npcDialogue.npcPortrait);

        // Misal set teks awal
        if (npcDialogue.dialogueLines.Length > 0)
            dialogueText.text = npcDialogue.dialogueLines[currentDialogueIndex];

        Debug.Log($"[DialogueController] Dialogue started with {npcDialogue.npcName}, index {currentDialogueIndex}");
    }


    public void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd?.Invoke();

        if (currentQuest != null && npcDialogue != null)
        {
            if (!npcDialogue.completedDialogueFlags.ContainsKey(currentQuest.questID))
            npcDialogue.completedDialogueFlags[currentQuest.questID] = true;

            npcDialogue.currentDialogueIndex = npcDialogue.questCompletedIndex;

            foreach (var followUp in npcDialogue.followUpQuests)
            {
                 if (followUp.quest != null && !QuestController.Instance.IsQuestActive(followUp.quest.questID))
                 {
                QuestController.Instance.AcceptQuest(followUp.quest);
                npcDialogue.currentDialogueIndex = followUp.triggerDialogueIndex;
                 }
             }
        }

    GiveQuestRewardOnce(currentQuest);

    // Reset untuk next dialogue
    npcDialogue = null;
    currentQuest = null;
    }

    public static void TriggerDialogueEnded(NPCDialogue dialogue)
    {
        OnDialogueEnded?.Invoke(dialogue, 0); // kasih default lastIndex = 0
    }

    public static void TriggerDialogueEnded(NPCDialogue dialogue, int lastIndex)
    {
        Debug.Log($"[DialogueController] Dialogue ended for {dialogue?.npcName}, last index {lastIndex}");
        OnDialogueEnded?.Invoke(dialogue, lastIndex); // ✅ sekarang sesuai signature
    }

    private void GiveQuestRewardOnce(Quest quest)
    {
        if (quest == null) return;
        if (!QuestController.Instance.IsQuestHandedIn(quest.questID))
        {
            RewardsController.Instance.GiveQuestReward(quest);
            QuestController.Instance.HandInQuest(quest.questID);
        }
    }


}
