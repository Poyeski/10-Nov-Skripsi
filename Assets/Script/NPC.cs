using UnityEngine;
using System.Collections;
using TMPro; // Importing TextMeshPro for UI text handling
using UnityEngine.UI; // Importing Unity UI for image handling

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData; // Reference to the NPCDialogue ScriptableObject
    private DialogueController dialogueUI; // Reference to the DialogueController for managing dialogue UI
    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    private void Start()
    {
        dialogueUI = DialogueController.Instance; // Get the instance of DialogueController
        
    }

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
       
        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait); // Set NPC info in the dialogue UI
        dialogueUI.ShowDialogueUI(true); // Show the dialogue UI
                
        PauseController.SetPause(true); // Pause the game

        //Type Line
        DisplayCurrentLine(); // Display the first line of dialogue
        
    }

    // Method to display the next line of dialogue
    void NextLine()
    {
        if (isTyping) 
        {
            //skip typing animation and show full line
            StopAllCoroutines();// Stop all coroutines to interrupt typing
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]); // Clear the dialogue text
            
            isTyping = false; // Set typing state to false
        }

        //Clear Choices
        dialogueUI.ClearChoices(); // Clear any existing choices in the dialogue UI

        //Check endDialogueLines
        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex]) ; //// Check if the current line is an end dialogue line
        {
            EndDialogue(); // End the dialogue if the current line is an end dialogue line
            return; // Exit the method to prevent further processing
        }

        //Check if choices & display

        foreach (DialogueChoice dialogueChoice in dialogueData.choices) // Iterate through each dialogue choice
        {
            if (dialogueChoice.dialogueIndex == dialogueIndex) // Check if the choice corresponds to the current dialogue index
            {
                foreach (string choice in dialogueChoice.choices) // Iterate through each choice text
                {
                    //display choices
                    DisplayChoices(dialogueChoice); // Display the choices in the dialogue UI

                    return; // Create a choice button for each choice
                }
            }
        }


        if (++dialogueIndex < dialogueData.dialogueLines.Length) // Check if there are more lines to display
        {
            DisplayCurrentLine(); // Display the current line of dialogue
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
        dialogueUI.SetDialogueText(""); // Clear the dialogue text

        // Check if the dialogue index is within bounds
        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter); // Update the dialogue text in the UI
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

    void DisplayChoices(DialogueChoice choice)
    { 
        for(int i=0; i < choice.choices.Length; i++) // Iterate through each choice
        {
            int nextIndex = choice.nextDialogueIndexes[i]; // Get the next dialogue index for the choice
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChoiceOption(nextIndex)); // Create a choice button and set its action to progress to the next index
        }
    }

    void ChoiceOption(int nextIndex)
    {
        dialogueIndex = nextIndex; // Set the dialogue index to the next index from the choice
        dialogueUI.ClearChoices(); // Clear any existing choices in the dialogue UI
        DisplayCurrentLine(); // Display the current line of dialogue
    }

    void DisplayCurrentLine()
    {
       StopAllCoroutines(); // Stop any ongoing typing coroutines
       StartCoroutine(TypeLine()); // Start typing the current line of dialogue
    }

    public void EndDialogue()
    {
        StopAllCoroutines(); // Stop all coroutines to ensure no typing is ongoing
                            
        isDialogueActive = false; // Set dialogue as inactive
        dialogueUI.SetDialogueText(""); // Clear the dialogue text
        dialogueUI.ShowDialogueUI(false); // Hide the dialogue panel
        PauseController.SetPause(false); // Resume the game
       
    }
}
