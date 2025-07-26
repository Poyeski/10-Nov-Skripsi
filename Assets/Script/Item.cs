using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class Item : MonoBehaviour
{
    public int ID; // Unique identifier for the item
    public string Name;

    public virtual void UseItem()
    {
        // Default implementation for using the item
        Debug.Log("Using item" + Name);
    }
    public virtual void PickUp()
    {
        Sprite itemIcon = GetComponent<UnityEngine.UI.Image>().sprite;//    Get the item icon from the Image component

        // Check if the ItemPickupUIController instance exists and show the item pickup UI
        if (ItemPickupUIController.Instance != null) // Check if the ItemPickupUIController instance exists
        {
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon); // Show the item pickup UI with the item name and icon
        }
        //else
        //{
        //    Debug.LogWarning("ItemPickupUIController instance is not set. Cannot show item pickup UI.");
        //}


    }
}
