using System.Collections.Generic;
using UnityEngine;

public class QuestFlagManager : MonoBehaviour
{
    public bool IsQuestCompleted(string questID) => GetFlag($"quest_{questID}_completed");
    public void MarkQuestCompleted(string questID) => SetFlag($"quest_{questID}_completed", true);

    public static QuestFlagManager Instance { get; private set; }

    private Dictionary<string, bool> flags = new();

    private void Awake()
    {
        //// ✅ Tambahan: buat QuestFlagManager tidak hancur saat ganti scene
        //if (Instance == null)
        //{
        //    Instance = this;
        //    DontDestroyOnLoad(gameObject); // <-- Tambahan baru
        //}
        //else
        //{
        //    Destroy(gameObject);
        //}

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool GetFlag(string flagID)
    {
        return flags.ContainsKey(flagID) && flags[flagID];
    }

    public void SetFlag(string flagID, bool value)
    {
        flags[flagID] = value;
        Debug.Log($"[QuestFlagManager] Flag '{flagID}' set to {value}");
    }

    public void ResetAllFlags()
    {
        flags.Clear();
    }

    // Save / Load hooks
    public Dictionary<string, bool> GetAllFlags() => new(flags);
    public void LoadFlags(Dictionary<string, bool> savedFlags) => flags = new(savedFlags);
}
