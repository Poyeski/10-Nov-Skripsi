using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterUIController : MonoBehaviour
{
    [SerializeField] private GameObject charEntryPrefab;  // Prefab untuk entry NPC
    [SerializeField] private Transform contentParent;      // Tempat instansi entry ditaruh (Content ScrollView)

    private HashSet<string> shownNPCNames = new(); // Supaya nama tidak ditampilkan dua kali

    public static CharacterUIController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Tampilkan NPC di list UI jika belum ada
    /// </summary>
    public void ShowNPC(string npcName, Sprite portrait)
    {
        if (shownNPCNames.Contains(npcName)) return; // Jika sudah ditampilkan, jangan duplikat

        GameObject entry = Instantiate(charEntryPrefab, contentParent);

        // Ambil komponen dalam entry (pastikan nama GameObject di prefab sesuai!)
        Image image = entry.transform.Find("CharImage")?.GetComponent<Image>();
        TMP_Text nameText = entry.transform.Find("CharNameText")?.GetComponent<TMP_Text>();

        if (image != null) image.sprite = portrait;
        if (nameText != null) nameText.text = npcName;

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

}
