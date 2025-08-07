using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Item;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public int slotCount = 10; // Total 10 slot, index 0-9

    private ItemDictionary itemDictionary;

    // Key mapping: index 1-9 = Digit1-Digit9, index 0 = tidak digunakan
    private Key[] hotbarKeys = new Key[]
    {
        Key.None,     // Index 0 tidak dipakai agar Digit1 = slot 1
        Key.Digit1,   // Index 1 → slot 1
        Key.Digit2,   // Index 2 → slot 2
        Key.Digit3,   // ...
        Key.Digit4,
        Key.Digit5,
        Key.Digit6,
        Key.Digit7,
        Key.Digit8,
        Key.Digit9
    };

    public PlayerAimWeapon playerWeapon;

    private int currentSlotIndex = -1;
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    void Awake()
    {
        itemDictionary = FindObjectOfType<ItemDictionary>();
    }

    void Update()
    {
        for (int i = 1; i < hotbarKeys.Length; i++) // Mulai dari index 1
        {
            if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {
                if (i >= slotCount) continue; // Hindari akses di luar batas panel

                Debug.Log($"[Hotbar] Tombol {hotbarKeys[i]} ditekan → akses slot {i}");
                SelectSlot(i);
                UseItemInSlot(i);
            }
        }
    }

    void UseItemInSlot(int index)
    {
        if (index < 0 || index >= hotbarPanel.transform.childCount) return;

        Slot slot = hotbarPanel.transform.GetChild(index).GetComponent<Slot>();
        if (slot.currentItem != null)
        {
            Item item = slot.currentItem.GetComponent<Item>();
            if (item != null && item.itemType != ItemType.Weapon)
            {
                item.UseItem();
            }
        }
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= hotbarPanel.transform.childCount) return;

        Transform slotTransform = hotbarPanel.transform.GetChild(index);
        Slot slot = slotTransform.GetComponent<Slot>();

        Debug.Log($"[Hotbar] Slot {index} selected. Item: {(slot.currentItem != null ? slot.currentItem.name : "null")}");

        if (slot == null || slot.currentItem == null) return;

        Item item = slot.currentItem.GetComponent<Item>();
        if (item != null && item.itemType == ItemType.Weapon)
        {
            playerWeapon.EquipWeapon(item);
        }

        if (slot.currentItem == null)
        {
            Debug.LogWarning($"[Hotbar] currentItem di slot {index} NULL. Jumlah anak di slot: {slot.transform.childCount}");
            if (slot.transform.childCount > 0)
            {
                GameObject child = slot.transform.GetChild(0).gameObject;
                Debug.Log($"Child pertama di slot {index}: {child.name}");
                Item cobaItem = child.GetComponent<Item>();
                if (cobaItem != null)
                {
                    Debug.Log($"Item ditemukan di child pertama! Assigning ke currentItem...");
                    slot.currentItem = child;
                }
            }
        }


        HighlightSlot(index);
    }

    void HighlightSlot(int index)
    {
        if (currentSlotIndex >= 0 && currentSlotIndex < hotbarPanel.transform.childCount)
        {
            Image prevImage = hotbarPanel.transform.GetChild(currentSlotIndex).GetComponent<Image>();
            if (prevImage != null) prevImage.color = normalColor;
        }

        Image selectedImage = hotbarPanel.transform.GetChild(index).GetComponent<Image>();
        if (selectedImage != null) selectedImage.color = selectedColor;

        currentSlotIndex = index;
    }

    public List<InventorySaveData> GetHotbarItems()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>();

        foreach (Transform slotTransform in hotbarPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>();
                invData.Add(new InventorySaveData
                {
                    itemID = item.ID,
                    slotIndex = slotTransform.GetSiblingIndex()
                });
            }
        }
        return invData;
    }

    public void SetHotbarItems(List<InventorySaveData> inventorySaveData)
    {
        foreach (Transform child in hotbarPanel.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, hotbarPanel.transform);
        }

        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < slotCount)
            {
                Slot slot = hotbarPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem = item;
                }
            }
        }

        if (hotbarPanel.transform.childCount > 1)
        {
            SelectSlot(1); // Default pilih slot 1
        }
    }
}





//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.InputSystem;
//using static Item;

//public class HotbarController : MonoBehaviour
//{
//    public GameObject hotbarPanel; // Reference to the hotbar panel GameObject
//    public GameObject slotPrefab; // Prefab for the hotbar slot
//    public int slotCount = 10; // Number of slots in the hotbar

//    private ItemDictionary itemDictionary; // Reference to the ItemDictionary scriptable object

//    private Key[] hotbarKeys; // Array to hold the keys assigned to each hotbar slot

//    // Code Baru Untuk Weapon Item
//    //public Slot[] hotbarSlots;
//    public PlayerAimWeapon playerWeapon;

//    // Start is called before the first frame update
//    void Awake()
//    {
//        itemDictionary = FindObjectOfType<ItemDictionary>(); // Find the ItemDictionary in the scene

//        hotbarKeys = new Key[slotCount]; // Initialize the hotbar keys array
//        for (int i = 0; i < slotCount; i++)
//        {
//            // Instantiate a new slot for each hotbar slot
//            hotbarKeys[i] = i < 9 ? (Key)((int)Key.Digit1 + i) : Key.Digit0; // Assign keys 1-9 and 0 to the hotbar slots
//        }
//    }

//    // Update is called once per frame
//    //void Update()
//    //{
//    //    // Code Baru Untuk Weapon Item
//    //    if (Keyboard.current.digit1Key.wasPressedThisFrame)
//    //    {
//    //        SelectSlot(0);
//    //    }


//    //    for (int i = 0; i < slotCount; i++)
//    //    {
//    //        // Check if the corresponding hotbar key is pressed
//    //        if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
//    //        {
//    //            UseItemInSlot(i); // Call the method to select the hotbar slot
//    //        }
//    //    }




//    //    void UseItemInSlot(int Index)
//    //    {
//    //        Slot slot = hotbarPanel.transform.GetChild(Index).GetComponent<Slot>(); // Get the slot component from the hotbar panel
//    //        if (slot.currentItem != null)
//    //        {
//    //            Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item in the slot
//    //            item.UseItem(); // Call the UseItem method on the item  

//    //        }
//    //    }

//    //}

//    //Code Baru Untuk Weapon
//    void Update()
//    {
//        for (int i = 0; i < slotCount; i++)
//        {
//            if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
//            {
//                SelectSlot(i);     // Equip senjata jika cocok
//                UseItemInSlot(i);  // Gunakan item jika bukan senjata
//            }
//        }
//    }

//    public List<InventorySaveData> GetHotbarItems()
//    {
//        List<InventorySaveData> invData = new List<InventorySaveData>(); // Create a list to hold the inventory data

//        foreach (Transform slotTransform in hotbarPanel.transform) // Loop through each slot in the inventory panel
//        {
//            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
//            if (slot.currentItem != null) // Check if there is an item in the slot
//            {
//                Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item

//                // Create a new InventorySaveData object and populate it with the item's ID and slot index
//                invData.Add(new InventorySaveData
//                {
//                    itemID = item.ID, // Get the item's ID
//                    slotIndex = slotTransform.GetSiblingIndex() // Get the index of the slot in the inventory

//                });
//            }
//        }
//        return invData; // Return the list of inventory data
//    }

//    public void SetHotbarItems(List<InventorySaveData> inventorySaveData)
//    {
//        //clear inventory panel to avoid duplicates
//        foreach (Transform child in hotbarPanel.transform)
//        {
//            Destroy(child.gameObject); // Destroy each child slot in the inventory panel
//        }

//        //create new slots based on the provided inventory data
//        for (int i = 0; i < slotCount; i++)
//        {
//            Instantiate(slotPrefab, hotbarPanel.transform); // Instantiate a new slot for each index
//        }

//        //populate the slots with items based on the provided inventory data
//        foreach (InventorySaveData data in inventorySaveData)
//        {
//            if (data.slotIndex < slotCount) // Check if the slot index is within the valid range
//            {
//                Slot slot = hotbarPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>(); // Get the slot at the specified index
//                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID); // Get the item prefab from the dictionary using the item ID
//                if (itemPrefab != null)
//                {
//                    GameObject item = Instantiate(itemPrefab, slot.transform); // Instantiate the item prefab in the slot
//                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
//                    slot.currentItem = item; // Assign the instantiated item to the slot
//                }

//            }
//        }
//    }
//    // Code Baru Untuk Weapon Item - Versi Revisi
//    public void SelectSlot(int index)
//    {
//        if (index < 0 || index >= slotCount) return;

//        Slot slot = hotbarPanel.transform.GetChild(index).GetComponent<Slot>();
//        if (slot == null || slot.currentItem == null) return;

//        Item item = slot.currentItem.GetComponent<Item>();
//        if (item != null && item.itemType == ItemType.Weapon)
//        {
//            playerWeapon.EquipWeapon(item);
//        }
//    }



//}
