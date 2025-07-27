using System.IO;
using Unity.Cinemachine;
using UnityEngine;
using System.Collections.Generic;

public class SaveController : MonoBehaviour
{
    private string saveLocation;// Location where the save data will be stored
    private InventoryController inventoryController; // Reference to the InventoryController script
    private HotbarController hotbarController; // Reference to the HotbarController script

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //define the save location
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindObjectOfType<InventoryController>(); // Find the InventoryController in the scene
        hotbarController = FindObjectOfType<HotbarController>(); // Find the HotbarController in the scene

        LoadGame(); // Load the game state when the script starts

        PrintSaveLocation(); // Debug.Log the save file location
    }

    //public void SaveGame()
    //{
    //    SaveData saveData = new SaveData
    //    {
    //        playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position, // Get the player's position
    //        mapBoundary = FindObjectOfType<CinemachineConfiner2D>().m_BoundingShape2D.name // Get the name of the current map boundary

    //    };
    //}


    // Save the current game state
    public void SaveGame()
    {
        CinemachineConfiner2D confiner = FindFirstObjectByType<CinemachineConfiner2D>();// Find the first CinemachineConfiner2D in the scene
        if (confiner != null && confiner.BoundingShape2D != null)
        {
            SaveData saveData = new SaveData
            {
                playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
                mapBoundary = confiner.BoundingShape2D.name,
                inventorySaveData = inventoryController.GetInventoryItems(),
                hotbarSaveData = hotbarController.GetHotbarItems()
            };


            File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData, true)); // Serialize the save data to JSON and write it to the file
        }
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation)) // Check if the save file exists
        {

            //SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation)); // Read the JSON data from the file and deserialize it into a SaveData object
            // playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition; // Set the player's position to the saved position
            //FindObjectOfType<CinemachineConfiner2D>().m_BoundingShape2D = gameObject.find(saveData.mapBoundary).GetComponent<BoxCollider2D>(); // Set the confiner's bounding shape to the saved map boundary

            string json = File.ReadAllText(saveLocation); // Read the JSON data from the file
            SaveData saveData = JsonUtility.FromJson<SaveData>(json); // Deserialize the JSON data into a SaveData object
            GameObject player = GameObject.FindGameObjectWithTag("Player"); // Find the player GameObject
            if (player != null)
            {
                player.transform.position = saveData.playerPosition; // Set the player's position to the saved position
            }
            CinemachineConfiner2D confiner = FindFirstObjectByType<CinemachineConfiner2D>(); // Find the first CinemachineConfiner2D in the scene
            
            //if (confiner != null && confiner.BoundingShape2D != null)
            //{
            //    confiner.BoundingShape2D.name = saveData.mapBoundary; // Set the confiner's bounding shape to the saved map boundary
            //}

            if (confiner != null)
            {
                GameObject boundaryObject = GameObject.Find(saveData.mapBoundary);

                // Check if the boundary object exists
                BoxCollider2D savedMapBoundary = GameObject.Find(saveData.mapBoundary)?.GetComponent<BoxCollider2D>(); // Find the saved map boundary by name and get its BoxCollider2D component
                MapController_Dynamic.Instance?.GenerateMap(savedMapBoundary); // Generate the map based on the current area
               
                if (boundaryObject != null)
                {
                    Collider2D newBoundary = boundaryObject.GetComponent<Collider2D>();
                    if (newBoundary != null)
                    {
                        confiner.BoundingShape2D = newBoundary;
                    }
                    else
                    {
                        Debug.LogWarning("Collider2D not found on boundary object: " + saveData.mapBoundary);
                    }
                }
                else
                {
                    Debug.LogWarning("Boundary object not found: " + saveData.mapBoundary);
                }
            }

            MapController_Manual.Instance?.HighlighArea(saveData.mapBoundary); // Highlight the area on the map based on the saved map boundary name
            

            inventoryController.SetInventoryItems(saveData.inventorySaveData); // Set the inventory items from the saved data
            hotbarController.SetHotbarItems(saveData.hotbarSaveData); // Set the hotbar items from the saved data
        }
        else
        {
            SaveGame(); // If the save file does not exist, create a new save
        
            MapController_Dynamic.Instance?.GenerateMap();
        }

    }

    public void PrintSaveLocation()
    {
        Debug.Log("Save file location: " + saveLocation);
    }
}
