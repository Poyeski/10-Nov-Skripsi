using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static NPCDialogue;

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
    public Quest requiredQuest;               
    public QuestRequirementMode requirementMode = QuestRequirementMode.None;
    public enum QuestRequirementMode
    {
        None,       // Tidak butuh quest sama sekali
        Active,     // Dialogue hanya muncul kalau quest sedang aktif
        Completed   // Dialogue hanya muncul kalau quest sudah di-hand-in (handed in)
    }
    [Header("Quest Talk Settings")]
    public string questTalkID; // ID untuk quest TalkNPC, default = npcName
    public string npcName; // Name of the NPC
    public Sprite npcPortrait; // Portrait of the NPC
    public string[] dialogueLines; // Array of dialogue lines
    public bool[] autoProgressLines; // Array indicating if each line should auto-progress
    public bool[] endDialogueLines; // Array indicating if each line ends the dialogue
    public float autoProgressDelay = 1.5f; // Delay before auto-progressing to the next line
    public float typingSpeed = 0.05f; // Speed at which dialogue is typed out
    public AudioClip voiceSound; // Sound effect played while typing out dialogue
    public float voicePitch = 1.0f; // Pitch of the voice sound effect

    public enum QuestRequirementType
    {
        Active,      // Quest harus sedang aktif
        Completed    // Quest harus sudah di-hand-in
    }

    [System.Serializable]
    public class DialogueChoiceRequirement
    {
        public Quest requiredQuest; // drag & drop SO
        public QuestRequirementType requirementType;
    }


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


    [Header("Re-Interact Lines")]
    [Tooltip("Lines that appear when player interacts again after finishing dialogue")]
    public string[] reInteractLines;
    public AudioClip[] reInteractVoiceSounds; // <-- tambahkan
    public float[] reInteractVoicePitch; // opsional kalau tiap line punya pitch berbeda

    //AFTER_END_DIALOGUE
    [Header("Quest On Dialogue Complete")]
    public Quest questOnDialogueComplete; // Quest yang diberikan saat dialog selesai
    public int dialogueEndIndex = -1;     // Index line yang dianggap akhir untuk trigger quest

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

    public string[] playerResponses; // Tambahan: jawaban detail Player

    [Header("Requirements Per Choice")]
    public DialogueChoiceRequirement[] requiredQuests; // 🔹 NEW

    //[HideInInspector]
    //public string[] requiredQuestIDPerChoice; // Disembunyikan dari Inspector, nanti kita tampilkan pakai custom drawer

    // ⬇️ Tambahan untuk syarat kemunculan tiap pilihan
    //public string[] requiredQuestIDPerChoice;

    public enum CharacterUIDisplayMode
    {
        [Tooltip("Show character UI when interacted with")]
        OnInteract,

        [Tooltip("Show character UI when visible on camera")]
        OnVisible
    }
}
