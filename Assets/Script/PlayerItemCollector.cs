using UnityEngine;

// This script is responsible for collecting items when the player collides with them
public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryController = FindObjectOfType<InventoryController>();

    }

    // This method is called when the Collider2D enters the trigger collider attached to the GameObject this script is attached to
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the collided GameObject has the tag "Item"
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>();// Get the Item component from the collided GameObject

            // Check if the item component is found in the collided GameObject
            if (item != null)
            {
                //add item to inventory
                bool itemAdded = inventoryController.AddItem(item.gameObject);

                //// If the item was successfully added to the inventory, call the PickUp method and destroy the item GameObject
                if (itemAdded)
                {
                    item.PickUp(); // Call the PickUp method on the item to handle any additional logic
                    Destroy(collision.gameObject); // Destroy the item GameObject if added successfully
                }
            }
        }
    }
}
