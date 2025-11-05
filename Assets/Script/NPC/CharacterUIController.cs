using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class CharacterUIController : MonoBehaviour
{
    public GameObject panelRoot; // drag CharacterDescriptionPage ke sini dari Inspector
    public TMP_Text charNameText;
    public Image charImage;
    public TMP_Text charDescriptionText;

    [SerializeField] private GameObject charEntryPrefab;  // Prefab untuk entry NPC
    [SerializeField] private Transform contentParent;      // Tempat instansi entry ditaruh (Content ScrollView)

    private HashSet<string> shownNPCNames = new(); // Supaya nama tidak ditampilkan dua kali


    public static CharacterUIController Instance { get; private set; }

    public List<string> GetKnownNPCNames()
    {
        return shownNPCNames.ToList();
    }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Bersihkan panel deskripsi di awal game
        var descUI = FindObjectOfType<CharacterUIDescription>();
        if (descUI != null) descUI.Clear();
    }

    /// <summary>
    /// Tampilkan NPC di list UI jika belum ada
    /// </summary>
    public void ShowNPC(string npcName, Sprite portrait, NPCDialogue data)
    {
        if (shownNPCNames.Contains(npcName)) return;

        GameObject entry = Instantiate(charEntryPrefab, contentParent);

        Image image = entry.transform.Find("CharImage")?.GetComponent<Image>();
        TMP_Text nameText = entry.transform.Find("CharNameText")?.GetComponent<TMP_Text>();

        if (image != null) image.sprite = portrait;
        if (nameText != null) nameText.text = npcName;

        // Tambahkan data dan event klik
        CharEntryUI entryUI = entry.GetComponent<CharEntryUI>();
        if (entryUI != null)
        {
            Button btn = entry.GetComponent<Button>();
            if (btn == null) btn = entry.GetComponentInChildren<Button>();
            entryUI.entryButton = btn;
            entryUI.Initialize(data);
        }



        shownNPCNames.Add(npcName);
    }



    /// <summary>
    /// Reset UI jika perlu (misal saat player pindah scene atau reset progress)
    /// </summary>
    public void ClearNPCList()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
        shownNPCNames.Clear();
    }

    public void Hide()
    {
        // Misal kamu pakai panel atau scrollview
        gameObject.SetActive(false);
    }

    public void ShowCharacterDetail(NPCDialogue data)
    {
        var descUI = FindObjectOfType<CharacterUIDescription>();
        if (descUI != null)
        {
            descUI.SetCharacterInfo(data.npcName, data.npcPortrait, data.npcBiography);
        }

    }

    public void SetCharacterInfo(string name, Sprite image, string description)
    {
        charNameText.text = name;
        charImage.sprite = image;
        charDescriptionText.text = description;

        if (panelRoot != null)
            panelRoot.SetActive(true); // tampilkan panel jika ada data
    }

    public void Clear()
    {
        charNameText.text = "";
        charImage.sprite = null;
        charDescriptionText.text = "";

        if (panelRoot != null)
            panelRoot.SetActive(false); // sembunyikan panel saat kosong
    }

    public void RestoreKnownNPCs(List<string> npcNames)
    {
        if (npcNames == null) return;

        // 🔹 REPLACE inside CharacterUIController.RestoreKnownNPCs(...)
        foreach (var npcName in npcNames)
        {
            // gunakan NPCDatabase yang sudah ada
            NPCDialogue npc = NPCDatabase.Instance?.GetDialogueByName(npcName);
            if (npc != null)
            {
                ShowNPC(npc.npcName, npc.npcPortrait, npc);
            }
            else
            {
                Debug.LogWarning($"[CharacterUIController] NPC '{npcName}' tidak ditemukan di NPCDatabase saat restore!");
            }
        }
    }

}
