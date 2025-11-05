using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharEntryUI : MonoBehaviour
{
    private NPCDialogue npcData;

    public Button entryButton;

    public void Initialize(NPCDialogue data)
    {
        npcData = data;
        if (entryButton != null)
            entryButton.onClick.AddListener(OnClickEntry);
    }

    private void OnClickEntry()
    {
        // Pindah ke halaman deskripsi
        CharacterUIDescription descUI = FindObjectOfType<CharacterUIDescription>();
        if (descUI != null && npcData != null)
        {
            descUI.SetCharacterInfo(npcData.npcName, npcData.npcPortrait, npcData.npcBiography);
        }

    }
}

