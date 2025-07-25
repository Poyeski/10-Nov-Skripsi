using System.Collections.Generic;// Required for List<T> and Dictionary<TKey, TValue>
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ItemDictionary : MonoBehaviour
{
    public List<Item> itemPrefabs;// List of item prefabs to be used in the game
    public Dictionary<int, GameObject> itemDictionary;// Dictionary to map item IDs to their corresponding GameObjects

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        // Initialize the dictionary
        itemDictionary = new Dictionary<int, GameObject>();
        //AutoIncrement ID for each item prefab
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            // Ensure the item prefab has a unique ID
            if (itemPrefabs[i] != null)
            {
                itemPrefabs[i].ID = i + 1; // Assigning ID starting from 1
            }

            // Iterate through each item in the prefab list and add it to the dictionary
            foreach (Item item in itemPrefabs)
            {
                itemDictionary[item.ID] = item.gameObject; // Add the item to the dictionary with its ID as the key
            }
        }
    }

    /// Method to retrieve the GameObject associated with a given item ID
    public GameObject GetItemPrefab(int itemID)
    {
       itemDictionary.TryGetValue(itemID, out GameObject prefab);// Try to get the prefab from the dictionary using the item ID

        if (prefab == null)
        {
            // If the prefab is not found, log a warning
            // This helps in debugging if an item ID is not correctly set up
             Debug.LogWarning($"Item with ID {itemID} not found in the dictionary.");
        }
        return prefab;// Return the prefab if found, otherwise null
    }

}
