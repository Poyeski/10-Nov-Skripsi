using System.Collections.Generic;// Required for List<T> and Dictionary<TKey, TValue>
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class ItemDictionary : MonoBehaviour
{   

    public List<Item> itemPrefabs;// List of item prefabs to be used in the game
    public Dictionary<int, GameObject> itemDictionary;// Dictionary to map item IDs to their corresponding GameObjects

    //// Awake is called when the script instance is being loaded
    //private void Awake()
    //{
    //    // Initialize the dictionary
    //    itemDictionary = new Dictionary<int, GameObject>();

    //    //AutoIncrement ID for each item prefab
    //    for (int i = 0; i < itemPrefabs.Count; i++)
    //    {
    //        // Ensure the item prefab has a unique ID
    //        if (itemPrefabs[i] != null)
    //        {
    //            itemPrefabs[i].ID = i + 1; // Assigning ID starting from 1
    //            itemDictionary[itemPrefabs[i].ID] = itemPrefabs[i].gameObject;//revisi 1 - buat benerin teleporter item gk bisa.
    //        }

    //        // Iterate through each item in the prefab list and add it to the dictionary
    //        //foreach (Item item in itemPrefabs)
    //        //{
    //        //    itemDictionary[item.ID] = item.gameObject; // Add the item to the dictionary with its ID as the key
    //        //}
    //    }
    //}

    ///// Method to retrieve the GameObject associated with a given item ID
    //public GameObject GetItemPrefab(int itemID)
    //{
    //   //itemDictionary.TryGetValue(itemID, out GameObject prefab);// Try to get the prefab from the dictionary using the item ID

    //    if (!itemDictionary.TryGetValue(itemID, out GameObject prefab))
    //    {
    //        Debug.LogWarning($"[ItemDictionary] Item {itemID} not found!");
    //    }
    //    else
    //    {
    //        Debug.Log($"[ItemDictionary] Found prefab for Item {itemID} → {prefab.name}");
    //    }


    //    if (prefab == null)
    //    {
    //        // If the prefab is not found, log a warning
    //        // This helps in debugging if an item ID is not correctly set up
    //         Debug.LogWarning($"Item with ID {itemID} not found in the dictionary.");
    //    }


    //    return prefab;// Return the prefab if found, otherwise null


    //}

    private void Awake()
    {
        // Initialize the dictionary
        itemDictionary = new Dictionary<int, GameObject>();

        // Assign unique IDs and register prefabs
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            if (itemPrefabs[i] != null)
            {
                // Kalau prefab sudah punya ID manual, jangan ditimpa.
                if (itemPrefabs[i].ID <= 0)
                {
                    itemPrefabs[i].ID = i + 1;
                }

                if (!itemDictionary.ContainsKey(itemPrefabs[i].ID))
                {
                    itemDictionary[itemPrefabs[i].ID] = itemPrefabs[i].gameObject;
                    Debug.Log($"[ItemDictionary] Register ID={itemPrefabs[i].ID} → {itemPrefabs[i].name}");
                }
                else
                {
                    Debug.LogWarning($"[ItemDictionary] Duplicate ID {itemPrefabs[i].ID} untuk {itemPrefabs[i].name}");
                }
            }
        }
    }

    /// Ambil prefab berdasarkan itemID
    public GameObject GetItemPrefab(int itemID)
    {
        if (!itemDictionary.TryGetValue(itemID, out GameObject prefab))
        {
            Debug.LogError($"[ItemDictionary] ❌ Item ID {itemID} tidak ditemukan!");
            return null;
        }

        return prefab;
    }

}
