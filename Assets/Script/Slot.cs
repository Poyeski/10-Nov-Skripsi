using UnityEngine;

public class Slot : MonoBehaviour
{
    public GameObject currentItem; // The item currently in the slot

    // Code Baru Untuk Weapon Item
    public Item GetItem()
    {
        return currentItem != null ? currentItem.GetComponent<Item>() : null;
    }

}
