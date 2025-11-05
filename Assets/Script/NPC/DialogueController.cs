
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
    public static event Action<NPCDialogue> OnDialogueEnded;

    public static DialogueController Instance { get; private set; } // Singleton instance for easy access
    
    public GameObject dialoguePanel;// Reference to the UI panel that displays dialogue
    public TMP_Text dialogueText, nameText; //
    public Image portraitImage; // Reference to the UI image for the NPC portrait
    public Transform choicesContainer; // Container for dialogue choices
    public GameObject choiceButtonPrefab; // Prefab for choice buttons

    [Header("Player Settings")]
    public Sprite playerPortrait;
    public AudioClip playerVoiceClip;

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
        TMP_Text tmp = choiceButton.GetComponentInChildren<TMP_Text>();

        // === SET TEXT ===
        tmp.text = choiceText;

        // === CUSTOM STYLE ===
        tmp.color = new Color(0f, 0f, 0f, 1f); // Warna hitam (R,G,B,A) 
        tmp.fontSize = 22;                     // Ukuran font
        tmp.alignment = TextAlignmentOptions.MidlineLeft; // Bisa diganti ke Center / Right sesuai keinginan

        // (Opsional) Tambahan efek visual:
        // tmp.fontStyle = FontStyles.Bold; // jika ingin bold
        tmp.textWrappingMode = TextWrappingModes.Normal; // jika ingin wrap
        // agar teks panjang tidak keluar area
        // tmp.outlineColor = Color.black;  // garis tepi teks
        // tmp.outlineWidth = 0.2f;         // ketebalan outline

        // === ADD BUTTON ACTION ===
        Button btn = choiceButton.GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            onClick?.Invoke();
            // ✨ Player response tidak lagi dijalankan di sini, cukup di NPC.cs
        });

        // === (Opsional) Tambahkan warna efek hover ===
        //ColorBlock colors = btn.colors;
        //colors.normalColor = new Color(0.25f, 0.25f, 0.25f, 1f);    // warna default tombol
        //colors.highlightedColor = new Color(0.4f, 0.4f, 0.8f, 1f);  // saat dihover
        //colors.pressedColor = new Color(0.2f, 0.2f, 0.6f, 1f);      // saat ditekan
        //btn.colors = colors;

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.9f, 0.9f, 0.9f, 1f);   // abu muda (background tombol normal)
        colors.highlightedColor = new Color(1f, 1f, 1f, 1f);    // putih saat hover
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);  // abu sedikit gelap saat ditekan
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        btn.colors = colors;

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

    public static void TriggerDialogueEnded(NPCDialogue dialogue)
    {
        OnDialogueEnded?.Invoke(dialogue);
    }
}
