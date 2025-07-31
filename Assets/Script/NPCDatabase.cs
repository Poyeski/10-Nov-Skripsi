using System.Collections.Generic;
using UnityEngine;

public class NPCDatabase : MonoBehaviour
{
    public static NPCDatabase Instance { get; private set; }

    private Dictionary<string, NPCDialogue> npcDict = new();


    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        RegisterAllNPCs();
    }

    // Daftarkan semua NPCDialogue yang ditemukan di scene
    private void RegisterAllNPCs()
    {
        NPCDialogue[] allNPCs = FindObjectsOfType<NPCDialogue>(true); // true: termasuk inactive
        foreach (NPCDialogue npc in allNPCs)
        {
            Debug.Log($"[NPCDatabase] Trying to register: {npc.npcName}");
            if (!string.IsNullOrEmpty(npc.npcName) && !npcDict.ContainsKey(npc.npcName))
            {
                npcDict.Add(npc.npcName, npc);
                Debug.Log($"[NPCDatabase] Registered: {npc.npcName}");
            }
        }

        Debug.Log($"[NPCDatabase] Total NPC registered: {npcDict.Count}");
    }


    // Ambil data NPC berdasarkan nama
    public NPCDialogue GetDialogueByName(string name)
    {
        npcDict.TryGetValue(name, out NPCDialogue data);
        return data;
    }

    public void Refresh()
    {
        npcDict.Clear(); // buang data lama
        RegisterAllNPCs(); // daftar ulang NPC
    }


}

