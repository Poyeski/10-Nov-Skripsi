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
}