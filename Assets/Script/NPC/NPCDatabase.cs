using System.Collections.Generic;
using UnityEngine;

public class NPCDatabase : MonoBehaviour
{
    public static NPCDatabase Instance { get; private set; }

    private Dictionary<string, NPCDialogue> npcDict = new();

    [Header("Manual List of NPC Dialogues (ScriptableObjects)")]
    public List<NPCDialogue> npcDialogueAssets; // 🆕 ← Drag semua ScriptableObject NPC ke sini lewat Inspector

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        RegisterAllNPCs();
    }

    private void RegisterAllNPCs()
    {
        // Daftarkan dari scene
        NPCDialogue[] sceneNPCs = FindObjectsOfType<NPCDialogue>(true);
        foreach (var npc in sceneNPCs)
        {
            Register(npc);
        }

        // 🆕 Daftarkan dari ScriptableObject manual
        foreach (var npc in npcDialogueAssets)
        {
            Register(npc);
        }

        Debug.Log($"[NPCDatabase] Total NPC registered: {npcDict.Count}");
    }

    private void Register(NPCDialogue npc)
    {
        if (npc == null || string.IsNullOrEmpty(npc.npcName)) return;

        if (!npcDict.ContainsKey(npc.npcName))
        {
            npcDict[npc.npcName] = npc;
            Debug.Log($"[NPCDatabase] Registered: {npc.npcName}");
        }
    }

    public NPCDialogue GetDialogueByName(string name)
    {
        npcDict.TryGetValue(name, out NPCDialogue data);
        return data;
    }

    public void Refresh()
    {
        npcDict.Clear();
        RegisterAllNPCs();
    }
}
