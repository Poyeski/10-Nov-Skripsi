using UnityEngine;
using System.IO;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition; // Player's position in the game world
    public string mapBoundary; // Name of the map boundary the player is currently in
}
