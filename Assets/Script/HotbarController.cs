using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel; // Reference to the hotbar panel GameObject
    public GameObject slotPrefab; // Prefab for the hotbar slot
    public int slotCount = 10; // Number of slots in the hotbar

    private ItemDictionary itemDictionary; // Reference to the ItemDictionary scriptable object

    private Key[] hotbarKeys; // Array to hold the keys assigned to each hotbar slot
    // Start is called before the first frame update
    void Awake()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>(); // Find the ItemDictionary in the scene

        hotbarKeys = new Key[slotCount]; // Initialize the hotbar keys array
        for (int i = 0; i < slotCount; i++)
        {
            // Instantiate a new slot for each hotbar slot
            hotbarKeys[i] = i < 9 ? (Key)((int)Key.Digit1 + i) : Key.Digit0; // Assign keys 1-9 and 0 to the hotbar slots
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < slotCount; i++)
        {
            // Check if the corresponding hotbar key is pressed
            if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {
                UseItemInSlot(i); // Call the method to select the hotbar slot
            }
        }


        void UseItemInSlot(int Index)
        {
            Slot slot = hotbarPanel.transform.GetChild(Index).GetComponent<Slot>(); // Get the slot component from the hotbar panel
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item in the slot
                item.UseItem(); // Call the UseItem method on the item  

            }
        }

    }

    public List<InventorySaveData> GetHotbarItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>(); // Create a list to hold the inventory data

        foreach (Transform slotTransform in hotbarPanel.transform) // Loop through each slot in the inventory panel
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            if (slot.currentItem != null) // Check if there is an item in the slot
            {
                Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item

                // Create a new InventorySaveData object and populate it with the item's ID and slot index
                invData.Add(new InventorySaveData
                {
                    itemID = item.ID, // Get the item's ID
                    slotIndex = slotTransform.GetSiblingIndex() // Get the index of the slot in the inventory

                });
            }
        }
        return invData; // Return the list of inventory data
    }

    public void SetHotbarItems(List<InventorySaveData> inventorySaveData)
    {
        //clear inventory panel to avoid duplicates
        foreach (Transform child in hotbarPanel.transform)
        {
            Destroy(child.gameObject); // Destroy each child slot in the inventory panel
        }

        //create new slots based on the provided inventory data
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, hotbarPanel.transform); // Instantiate a new slot for each index
        }

        //populate the slots with items based on the provided inventory data
        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount) // Check if the slot index is within the valid range
            {
                Slot slot = hotbarPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>(); // Get the slot at the specified index
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID); // Get the item prefab from the dictionary using the item ID
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform); // Instantiate the item prefab in the slot
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
                    slot.currentItem = item; // Assign the instantiated item to the slot
                }

            }
        }
    }

}
