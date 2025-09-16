using System;// Required for List<T>
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;


public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary; // Reference to the item dictionary for managing items

    public GameObject inventoryPanel; // The UI panel for the inventory
    public GameObject slotPrefab; // The prefab for each inventory slot
    public int slotCount;// The number of slots in the inventory
    public GameObject[] itemPrefabs;// The prefabs for the items that can be placed in the inventory


    public static InventoryController Instance { get; private set; } // Singleton instance of the InventoryController
    Dictionary<int, int> itemsCountCache = new();
    public event Action OnInventoryChanged; // Event to notify when the inventory changes



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Ensure only one instance of InventoryController exists
            return;
        }

        Instance = this; // Set the current instance as the singleton instance
        DontDestroyOnLoad(gameObject); // ✅ penting untuk cross-scene
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
        EnsureSlotsExist(); // tambahkan ini
        RebuildItemCounts();
    }


    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Update reference panel tiap scene jika null
        if (inventoryPanel == null)
            inventoryPanel = GameObject.Find("InventoryPage");

        if (inventoryPanel != null)
        {
            EnsureSlotsExist();
            RebuildItemCounts();
        }

        // Pastikan itemDictionary masih valid
        if (itemDictionary == null)
            itemDictionary = FindObjectOfType<ItemDictionary>();
    }

    private void EnsureSlotsExist()
    {
        Debug.Log($"[OnSceneLoaded] Slots count = {inventoryPanel.transform.childCount}");

        int currentSlotCount = inventoryPanel.transform.childCount;
        for (int i = currentSlotCount; i < slotCount; i++)
        {
            // revisi 1 - buat benerin teleporter item gk bisa.

            Instantiate(slotPrefab, inventoryPanel.transform);
            //GameObject slotObj = Instantiate(slotPrefab, inventoryPanel.transform);
            //slotObj.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            //--------------------------------------------------

        }


    }
    


    public void RebuildItemCounts()
    {
        itemsCountCache.Clear(); // Clear the cache before rebuilding it

        foreach (Transform slotTransform in inventoryPanel.transform)// Loop through each slot in the inventory panel
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item in the slot
                if (item != null)
                {
                    itemsCountCache[item.ID] = itemsCountCache.GetValueOrDefault(item.ID, 0) + item.quantity; // Increment the count for the item ID
                }
            }
        }

        OnInventoryChanged?.Invoke(); // Notify subscribers that the inventory has changed
    }

    public Dictionary<int, int> GetItemCounts() => itemsCountCache; // Return the cache of item counts

    public bool AddItem(GameObject itemPrefab)
    {
        Item itemToAdd = itemPrefab.GetComponent<Item>(); // Get the Item component from the item prefab
        if (itemToAdd == null) return false;// Return false if the item prefab does not have an Item component

        //check if we have this item type in the inventory
        foreach (Transform slotTransform in inventoryPanel.transform) // Loop through each slot in the inventory panel
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            if (slot != null && slot.currentItem != null) // Check if the slot is empty
            {
                Item slotItem = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item in the slot
                if (slotItem != null && slotItem.ID == itemToAdd.ID)
                {
                    //if same item, stack them
                    slotItem.AddToStack(); // Increase the quantity of the item in the slot
                    RebuildItemCounts(); // Rebuild the item counts cache
                    return true; // Item added successfully by stacking
                }
            }
        }

        //look for empty slot in the inventory
        foreach (Transform slotTransform in inventoryPanel.transform) // Loop through each slot in the inventory panel
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            if (slot != null && slot.currentItem == null) // Check if the slot is empty
            {
                GameObject newItem = Instantiate(itemPrefab, slot.transform); // Instantiate the item prefab in the slot
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
                slot.currentItem = newItem; // Assign the instantiated item to the slot
                return true; // Item added successfully
            }
        }
        Debug.Log("inventory is full!"); // Log a message if no empty slot is found
        return false; // Return false if the inventory is full
    }

    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>(); // Create a list to hold the inventory data

        foreach (Transform slotTransform in inventoryPanel.transform) // Loop through each slot in the inventory panel
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            if (slot.currentItem != null) // Check if there is an item in the slot
            {
                Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item

                // Create a new InventorySaveData object and populate it with the item's ID and slot index
                invData.Add(new InventorySaveData
                {
                    itemID = item.ID, // Get the item's ID
                    slotIndex = slotTransform.GetSiblingIndex(), // Get the index of the slot in the inventory
                    quantity = item.quantity // Get the quantity of the item in the slot
                });
            }
        }
        return invData; // Return the list of inventory data
    }

    //public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    //{
    //    //clear inventory panel to avoid duplicates
    //    foreach (Transform child in inventoryPanel.transform)
    //    {
    //        Destroy(child.gameObject); // Destroy each child slot in the inventory panel
    //    }

    //    //create new slots based on the provided inventory data
    //    for (int i = 0; i < slotCount; i++)
    //    {
    //        Instantiate(slotPrefab, inventoryPanel.transform); // Instantiate a new slot for each index
    //    }

    //    //populate the slots with items based on the provided inventory data
    //    foreach (InventorySaveData data in inventorySaveData)
    //    {
    //        if (data.slotIndex < slotCount) // Check if the slot index is within the valid range
    //        {
    //            Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>(); // Get the slot at the specified index
    //            GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID); // Get the item prefab from the dictionary using the item ID
    //            if (itemPrefab != null)
    //            {
    //                GameObject item = Instantiate(itemPrefab, slot.transform); // Instantiate the item prefab in the slot
    //                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot

    //                Item itemComponent = item.GetComponent<Item>(); // Get the Item component from the instantiated item
    //                if (itemComponent != null && data.quantity > 1)
    //                {
    //                    itemComponent.quantity = data.quantity;
    //                    itemComponent.UpdateQuantityDisplay(); // Update the quantity display for the item
    //                }

    //                slot.currentItem = item; // Assign the instantiated item to the slot
    //            }

    //        }
    //    }

    //    RebuildItemCounts(); // Rebuild the item counts cache after setting the inventory items
    //}



    public void SetInventoryItems(List<InventorySaveData> inventorySaveData)
    {


        Debug.Log($"[SetInventoryItems] Restoring {inventorySaveData.Count} items...");

        //if (inventoryPanel == null) return;
        //if (inventoryPanel == null) throw new Exception(); //revisi 1
        if (inventoryPanel == null)
        {
            Debug.LogError("[SetInventoryItems] ❌ inventoryPanel NULL!");
            return;
        }

        EnsureSlotsExist(); // Pastikan jumlah slot sesuai slotCount

        // Clear semua item, tapi jangan destroy slot
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem != null)
            {
                Destroy(slot.currentItem);
                slot.currentItem = null;
            }
        }

        Debug.Log($"[SetInventoryItems] Start restoring items. Count={inventorySaveData.Count}, Slots={inventoryPanel.transform.childCount}");

        // Populate items dari save data
        foreach (InventorySaveData data in inventorySaveData)
        {
            Debug.Log($"[SetInventoryItems] Try Slot={data.slotIndex}, ItemID={data.itemID}, Qty={data.quantity}");

            // hasil revisi 1 - teleporter item

            //if (data.slotIndex < inventoryPanel.transform.childCount)
            //{
            //    Debug.LogError($"[SetInventoryItems] ❌ SlotIndex {data.slotIndex} diluar jangkauan (Slot count={inventoryPanel.transform.childCount})");
            //    continue;

            //    Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
            //    if (slot != null)
            //    {
            //        GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);

            //        if (itemPrefab == null)
            //        {
            //            Debug.LogError($"[SetInventoryItems] ❌ ItemID {data.itemID} tidak ditemukan di ItemDictionary!");
            //            continue;
            //        }

            //        if (itemPrefab != null)
            //        {
            //            GameObject item = Instantiate(itemPrefab, slot.transform);
            //            item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            //            Item itemComponent = item.GetComponent<Item>();

            //            //revisi 1 - buat benerin teleporter item gk bisa.

            //            //if (itemComponent != null && data.quantity > 1)
            //            //{
            //            //    itemComponent.quantity = data.quantity;
            //            //    itemComponent.UpdateQuantityDisplay();
            //            //}

            //            if (itemComponent != null)
            //            {
            //                itemComponent.quantity = data.quantity;
            //                itemComponent.UpdateQuantityDisplay();
            //            }
            //            //--------------------------------------------------

            //            slot.currentItem = item;
            //            Debug.Log($"[SetInventoryItems] ✅ Restored Item={itemPrefab.name} ke Slot={data.slotIndex}, Qty={data.quantity}");
            //        }
            //        else
            //        {
            //            Debug.LogWarning($"[SetInventoryItems] SlotIndex {data.slotIndex} diluar range ({inventoryPanel.transform.childCount})");
            //        }
            //    }
            //}

            if (data.slotIndex < 0 || data.slotIndex >= inventoryPanel.transform.childCount)
            {
                Debug.LogError($"[SetInventoryItems] ❌ SlotIndex {data.slotIndex} diluar range (0 - {inventoryPanel.transform.childCount - 1})");
                continue;
            }

            GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
            if (itemPrefab == null)
            {
                Debug.LogError($"[SetInventoryItems] ❌ ItemID {data.itemID} tidak ditemukan di ItemDictionary!");
                continue;
            }

            Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();

            if (slot == null)
            {
                Debug.LogError($"[SetInventoryItems] ❌ Slot object di index {data.slotIndex} tidak punya komponen Slot!");
                continue;
            }

            GameObject item = Instantiate(itemPrefab, slot.transform);
            item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            Item itemComponent = item.GetComponent<Item>();
            if (itemComponent != null)
            {
                itemComponent.quantity = data.quantity;
                itemComponent.UpdateQuantityDisplay();
            }

            slot.currentItem = item;

            Debug.Log($"[SetInventoryItems] ✅ Restored ItemID={data.itemID} Qty={data.quantity} ke Slot={data.slotIndex}");

            //if (slot != null)
            //{


            //    if (itemPrefab == null)
            //    {
            //        Debug.LogError($"[SetInventoryItems] ❌ ItemID {data.itemID} tidak ditemukan di ItemDictionary!");
            //        continue;
            //    }

            //    GameObject item = Instantiate(itemPrefab, slot.transform);
            //    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            //    Item itemComponent = item.GetComponent<Item>();
            //    if (itemComponent != null)
            //    {
            //        itemComponent.quantity = data.quantity;
            //        itemComponent.UpdateQuantityDisplay();
            //    }

            //    slot.currentItem = item;
            //    Debug.Log($"[SetInventoryItems] ✅ Restored Item={itemPrefab.name} ke Slot={data.slotIndex}, Qty={data.quantity}");
            //}

        }

        //-------

        LayoutRebuilder.ForceRebuildLayoutImmediate(inventoryPanel.GetComponent<RectTransform>());
        RebuildItemCounts();
    }



    public void RemoveItemsFromInventory(int itemID, int amountToRemove)
    {
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            if (amountToRemove <= 0) break; // Exit if no more items need to be removed

            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            
            // Check if the slot has a current item
            if (slot?.currentItem?.GetComponent<Item>() is Item item && item.ID == itemID)
            {
                int removed = Mathf.Min(amountToRemove, item.quantity); // Determine how much to remove, ensuring it doesn't exceed the current quantity
                item.RemoveFromStack(removed); // Remove the specified amount from the item's stack
                amountToRemove -= removed; // Decrease the amount to remove by the amount removed
            
                if(item.quantity == 0)
                {
                    Destroy(slot.currentItem); // Destroy the item GameObject if its quantity reaches zero
                    slot.currentItem = null; // Clear the current item reference in the slot
                }
            }
        }

        RebuildItemCounts();
    }

}