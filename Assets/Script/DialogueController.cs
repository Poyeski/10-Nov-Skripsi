using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance { get; private set; } // Singleton instance for easy access
    
    public GameObject dialoguePanel;// Reference to the UI panel that displays dialogue
    public TMP_Text dialogueText, nameText; //
    public Image portraitImage; // Reference to the UI image for the NPC portrait
    public Transform choicesContainer; // Container for dialogue choices
    public GameObject choiceButtonPrefab; // Prefab for choice buttons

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

    public void SetNPCInfo(string npcName, Sprite portrait)
    {
        nameText.text = npcName; // Set the NPC name in the UI
        portraitImage.sprite = portrait; // Set the NPC portrait image in the UI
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

    public GameObject CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick)
    {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choicesContainer); // Instantiate a new choice button from the prefab
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText; // Set the text of the choice button
        choiceButton.GetComponent<Button>().onClick.AddListener(onClick); // Add the click listener to the button
        return choiceButton; // Return the created choice button
    }
    
}
