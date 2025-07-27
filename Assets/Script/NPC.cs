using UnityEngine;
using System.Collections;
using TMPro; // Importing TextMeshPro for UI text handling
using UnityEngine.UI; // Importing Unity UI for image handling

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData; // Reference to the NPCDialogue ScriptableObject
    public GameObject dialoguePanel;// Reference to the UI panel that displays dialogue
    public TMP_Text dialogueText, nameText; //
    public Image portraitImage; // Reference to the UI image for the NPC portrait

    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    public bool CanInteract()
    {
        return !isDialogueActive; // Can interact if dialogue is not active

    }

    public void Interact()
    {
        if (dialogueData == null || (PauseController.IsGamePaused && !isDialogueActive))
            return;

        if (!isDialogueActive)
        {
            StartDialogue();
        }
        else
        {
            NextLine();
        }
    }


    void StartDialogue()
    {
        isDialogueActive = true; // Set dialogue as active
        dialogueIndex = 0; // Reset dialogue index
        
        nameText.SetText(dialogueData.npcName); // Set the NPC name in the UI
        portraitImage.sprite = dialogueData.npcPortrait; // Set portrait image in the UI
        
        dialoguePanel.SetActive(true); // Show the dialogue panel
        PauseController.SetPause(true); // Pause the game

        //Type Line
        StartCoroutine(TypeLine()); // Start typing the first line of dialogue
    }

    // Method to display the next line of dialogue
    void NextLine()
    {
        if (isTyping) 
        {
            StopAllCoroutines();// Stop all coroutines to interrupt typing
            dialogueText.SetText(dialogueData.dialogueLines[dialogueIndex]); // Set the current line immediately
            isTyping = false; // Set typing state to false
        }
        else if(++dialogueIndex < dialogueData.dialogueLines.Length) // Check if there are more lines to display
        {
            
            StartCoroutine(TypeLine()); // Start typing the next line
        }
        else // If no more lines, end the dialogue
        {
            //End Dialogue
            EndDialogue();
        }
        
    }

    // Method to progress to the next line of dialogue
    IEnumerator TypeLine()
    {
        isTyping = true; // Set typing state to true
        dialogueText.SetText(""); // Clear the dialogue text

        // Check if the dialogue index is within bounds
        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter; // Append each letter to the dialogue text
            SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch); // Play the voice sound effect
            yield return new WaitForSeconds(dialogueData.typingSpeed); // Wait for typing speed duration
        }

        isTyping = false; // Set typing state to false

        
        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex]) //
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay); // Wait for auto-progress delay
           //DisplayNextLine
           NextLine(); // Automatically progress to the next line
        }
    }

    public void EndDialogue()
    {
        StopAllCoroutines(); // Stop all coroutines to ensure no typing is ongoing
                            
        isDialogueActive = false; // Set dialogue as inactive
        dialogueText.SetText(""); // Clear the dialogue text
        dialoguePanel.SetActive(false); // Hide the dialogue panel
        PauseController.SetPause(false); // Resume the game
       
    }
}
