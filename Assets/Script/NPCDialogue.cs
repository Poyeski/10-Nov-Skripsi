using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

// This script defines a ScriptableObject for NPC dialogue in a Unity game.
[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]


public class NPCDialogue : ScriptableObject 
{
    [Header("Dialogue Type")]
    public bool isDefaultDialogue = false;

    [Header("Dialogue Conditions")]
    public QuestFlag requiredFlag;     // Flag yang harus ada
    public bool requiredFlagValue = true;

    [Header("Dialogue Effects")]
    public QuestFlag setFlagOnStart;   // Flag yang diubah ketika dialog mulai
    public bool setFlagValue = true;

    [Header("Quest Requirement")]
    public Quest requiredQuest;            // Quest yang harus ada
    public bool requireQuestCompleted = true; // True = harus completed, False = cukup active


    public string npcName; // Name of the NPC
    public Sprite npcPortrait; // Portrait of the NPC
    public string[] dialogueLines; // Array of dialogue lines
    public bool[] autoProgressLines; // Array indicating if each line should auto-progress
    public bool[] endDialogueLines; // Array indicating if each line ends the dialogue
    public float autoProgressDelay = 1.5f; // Delay before auto-progressing to the next line
    public float typingSpeed = 0.05f; // Speed at which dialogue is typed out
    public AudioClip voiceSound; // Sound effect played while typing out dialogue
    public float voicePitch = 1.0f; // Pitch of the voice sound effect

    public DialogueChoice[] choices; // Array of dialogue choices available to the player

    // What does he say while quest is in progress
    public int questInProgressIndex;// Index of the dialogue line that is in progress for a quest, if applicable
    // What does he say when quest is completed
    public int questCompletedIndex; // Index of the dialogue line that indicates quest completion, if applicable
    //quest NPC gives
    public Quest quest; // Reference to the quest associated with this dialogue

    // NEW: How to display character UI
    public CharacterUIDisplayMode displayMode = CharacterUIDisplayMode.OnVisible;

    [TextArea(3, 10)]
    public string npcBiography; // Biografi NPC untuk halaman deskripsi karakter

    //[Header("Quest After Dialogue End")]
    //public Quest[] followUpQuests; // Quest yang otomatis diberikan setelah semua dialogue selesai

    [System.Serializable]
    public class FollowUpQuestCondition
    {
        public Quest quest;             // Quest yang diberikan
        public int triggerDialogueIndex; // Index line dialogue yang memicu quest ini
    }

    //[TextArea] public string[] dialogueLines;

    [Header("Quest Data")]
    public bool hasQuest;
    //public Quest quest; // ScriptableObject Quest

    [Header("Quest After Dialogue End")]
    public List<FollowUpQuestCondition> followUpQuests;

    [HideInInspector]
    public Dictionary<string, bool> completedDialogueFlags = new Dictionary<string, bool>();

    [HideInInspector]
    public int currentDialogueIndex = 0;

}

public enum CharacterUIDisplayMode
{
    OnInteract,
    OnVisible
}

[System.Serializable]
public class  DialogueChoice
{
    //Dialogue line where this choice appear
    public int dialogueIndex;// Index of the dialogue line that this choice corresponds to
    //player response options
    public string[] choices; // Array of choices for the dialogue
    //where choices leads
    public int[] nextDialogueIndexes; // Array of indices for the next dialogue lines corresponding to each choice
    // If choice gives quest
    public bool[] givesQuest; // Array indicating if each choice gives a quest

    public Quest[] questPerChoice; // Quest spesifik yang diberikan untuk setiap pilihan

    // Tambahan: jawaban detail Player
    public string[] playerResponses;

    // ⬇️ Tambahan untuk syarat kemunculan tiap pilihan
    public string[] requiredQuestIDPerChoice;

    public enum CharacterUIDisplayMode
    {
        [Tooltip("Show character UI when interacted with")]
        OnInteract,

        [Tooltip("Show character UI when visible on camera")]
        OnVisible
    }
}
