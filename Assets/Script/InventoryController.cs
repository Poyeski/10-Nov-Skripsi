using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public GameObject inventoryPanel; // The UI panel for the inventory
    public GameObject slotPrefab; // The prefab for each inventory slot
    public int slotCount;// The number of slots in the inventory
    public GameObject[] itemPrefabs;// The prefabs for the items that can be placed in the inventory

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < slotCount; i++)// Loop through the number of slots
        {
            Slot slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<Slot>();// Instantiate a new slot from the prefab
            if (i < itemPrefabs.Length)
            {
                GameObject item = Instantiate(itemPrefabs[i], slot.transform); // Instantiate an item from the prefab
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
                slot.currentItem = item; // Assign the item to the slot
            }
            else
            {
                slot.currentItem = null; // No item for this slot
            }
        }
    }

}
