using UnityEngine;
using System.IO;
using NUnit.Framework;
using System.Collections.Generic;// Required for List<T>

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition; // Player's position in the game world
    public string mapBoundary; // Name of the map boundary the player is currently in
    public List<InventorySaveData> inventorySaveData; // Data related to the player's inventory
    public List<InventorySaveData> hotbarSaveData; // List to hold hotbar save data for multiple items
    public List<ChestSaveData> chestSaveData; // List to hold chest save data for multiple chests
    public List<QuestProgress> questProgressData; // List to hold quest progress data for multiple quests
    public List<string> handinQuestIDs; // List of quest IDs that can be handed in

    // Tambahan untuk sistem karakter
    public List<string> knownNPCNames = new(); // Nama-nama NPC yang pernah dikenali
}

[System.Serializable]
public class ChestSaveData
{
    public string chestID; // Unique identifier for the chest
    public bool isOpened; // Indicates whether the chest has been opened
}