//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.EventSystems; // Tambahan ini

// Code Baru Untuk Weapon Item
public enum WeaponType
{
    Pistol,
    SMG,
    LMG,
    Sniper,
    AssaultRifle,
    BoltAction
}
// Code Baru Untuk Weapon Item
public enum ItemType
{
    Consumable,
    Weapon
}

public class Item : MonoBehaviour, IPointerClickHandler
{
    public int ID; // Unique identifier for the item
    public string Name;
    public int quantity = 1; // Quantity of the item

    public string Description; // Tambahan: deskripsi item
    public Sprite Icon;        // Tambahan: sprite/icon item


    private TMP_Text quantityText; // Reference to the TextMeshPro text component for displaying quantity

    public void Awake()
    {
       
        // Get the TextMeshPro text component for displaying quantity
       quantityText = GetComponentInChildren<TMP_Text>();
       UpdateQuantityDisplay(); // Initialize the quantity display
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount; // Increase the quantity of the item by the specified amount
        UpdateQuantityDisplay(); // Update the quantity display
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity); // Determine how much to remove, ensuring it doesn't exceed the current quantity
        quantity -= removed; // Decrease the quantity of the item
        UpdateQuantityDisplay(); // Update the quantity display
        return removed; // Return the amount removed
    }
    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject); // Create a clone of the item GameObject
        Item cloneItem = clone.GetComponent<Item>(); // Get the Item component from the cloned GameObject
        cloneItem.quantity = newQuantity;// Set the quantity of the cloned item to the specified new quantity
        cloneItem.UpdateQuantityDisplay(); // Update the quantity display for the cloned item
        return clone; // Return the cloned GameObject
    }

    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : ""; // Update the quantity display, hide if quantity is 1
        }
        
    }
    


    public virtual void UseItem()
    {
        // Default implementation for using the item
        Debug.Log("Using item" + Name);
    }
    public virtual void ShowPopUp()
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

    public void OnPointerClick(PointerEventData eventData)
    {
        // Pastikan komponen deskripsi ada
        if (UIInventoryDescription.Instance != null)
        {
            UIInventoryDescription.Instance.SetDescription(
                Icon != null ? Icon : GetComponent<Image>().sprite,
                Name,
                Description
            );
        }
    }

    // Code Baru Untuk Weapon Item
    public ItemType itemType;

    [Header("Weapon Data (only if itemType == Weapon)")]
    public WeaponType weaponType;
    public float weaponDamage = 10f;
    public float weaponFireRate = 1f;
    public GameObject bulletPrefabOverride; // Bisa kosong, default bulletPrefab akan digunakan


}
