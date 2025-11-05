using UnityEngine;
using System.IO;
using NUnit.Framework;
using System.Collections.Generic;// Required for List<T>

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public string mapBoundary;
    public List<InventorySaveData> inventorySaveData;
    public List<InventorySaveData> hotbarSaveData;
    public List<ChestSaveData> chestSaveData;
    public List<QuestProgress> questProgressData; // quest aktif
    public List<QuestProgress> cancelledQuestData; // ⬅ quest yang dibatalkan/bypassed
    public List<string> handinQuestIDs;

    //tambahan dari fauzan
    public string sceneName;
    public int sceneBuildIndex;

    public List<string> knownNPCs = new(); // <--- Tambahan;

    // Tambahan untuk sistem karakter
    public List<string> knownNPCNames = new();

    // 🔹 Tambahan: daftar musuh
    public List<EnemySaveData> enemyStates = new List<EnemySaveData>();
    // 🔹 Tambahan untuk boss
    public List<BossSaveData> bossStates = new List<BossSaveData>();
    // 🔹 Tambahan untuk Ally
    public List<AllySaveData> allyStates = new List<AllySaveData>();

    // 🔹 Tambahan untuk VIP
    public List<VIPSaveData> vipStates = new List<VIPSaveData>();

}

[System.Serializable]
public class ChestSaveData
{
    public string chestID; // Unique identifier for the chest
    public bool isOpened; // Indicates whether the chest has been opened
}

[System.Serializable]
public class EnemySaveData
{
    public string enemyID; // unik per musuh
    public bool isDead;
    public Vector3 position; //comment: simpan posisi musuh
}

[System.Serializable]
public class BossSaveData
{
    public string bossID;
    public bool isDead;
    public Vector3 position; // opsional kalau mau simpan posisi
}

[System.Serializable]
public class AllySaveData
{
    public string allyID;
    public bool isDead;
    public Vector3 position; // kalau mau simpan posisi terakhir juga
}

[System.Serializable]
public class VIPSaveData
{
    public string vipID;
    public bool isDead;
    public Vector3 position; // kalau mau simpan posisi terakhir juga
}

