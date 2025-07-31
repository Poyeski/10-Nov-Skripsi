using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    public float minDropDistance = 2f; // Minimum distance required to drop the item outside the inventory
    public float maxDropDistance = 3f; // Maximum distance allowed to drop the item outside the inventory

    private InventoryController inventoryController;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        inventoryController = InventoryController.Instance; // Get the instance of InventoryController to access inventory-related methods and properties
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        // This method is called when the user starts dragging the item
        originalParent = transform.parent;// Store the original parent of the item being dragged
        transform.SetParent(transform.root);// Move the item to the root of the canvas to avoid being blocked by other UI elements
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false; // Disable raycast blocking to allow other UI elements to receive events while dragging
            canvasGroup.alpha = 0.6f;// Make the item semi-transparent while dragging
        }
    }
        
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; // Update the item's position to follow the mouse cursor
    }
    public void OnEndDrag(PointerEventData eventData)
    {
         
        // Reset the item's parent and properties after dragging
        canvasGroup.blocksRaycasts = true; // Re-enable raycast blocking after dragging
        canvasGroup.alpha = 1f; // Restore the item's opacity

        // Check if the item was dropped on a slot
        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>(); // Check if the item was dropped on a slot

        if (dropSlot == null) // If the item was not dropped on a slot, check if the pointer is over an item
        {
            GameObject item = eventData.pointerEnter;// Get the item under the pointer if it exists
            if (item != null) // Check if the pointer is over an item
            {
                dropSlot = item.GetComponentInParent<Slot>(); // If the pointer is over an item, get its slot
            }
        }

        Slot originalSlot = originalParent.gameObject.GetComponent<Slot>(); // Get the original slot where the item was before dragging

        Debug.Log(originalParent.gameObject.name); // Log the name of the original parent slot for debugging purposes

        if (dropSlot != null)           
        {
            //swap items between slots
            if (dropSlot.currentItem != null)
            {
                Item draggedItem = GetComponent<Item>(); // Get the Item component from the dragged item
                Item targetItem = dropSlot.currentItem.GetComponent<Item>(); // Get the Item component from the item currently in the drop slot

                if (draggedItem.ID == targetItem.ID)
                {
                    targetItem.AddToStack(draggedItem.quantity); // Add the quantity of the dragged item to the item in the drop slot
                    originalSlot.currentItem = null; // Clear the original slot since the item was stacked
                    dropSlot.currentItem.transform.SetParent(dropSlot.transform); // Move the item currently in the drop slot to its own slot // problem
                    GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in its new slot or original position
                    Destroy(gameObject); // Destroy the UI representation of the dragged item
                    return; // Exit the method after stacking
                }
                else 
                {
                    //slot has an item - swap items
                    transform.SetParent(originalParent); // Move the dragged item back to its original parent slot
                    dropSlot.currentItem.transform.SetParent(originalSlot.transform);// Move the item currently in the drop slot back to the original slot
                    originalSlot.currentItem = dropSlot.currentItem; // Move the item from the drop slot back to the original slot
                    dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the original slot

                    //move item into the drop slot
                    transform.SetParent(dropSlot.transform); // Move the dragged item to the drop slot
                    dropSlot.currentItem = gameObject; // Assign the dragged item to the drop slot
                    GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in its new slot or original position
                }
            }
            else
            {
                // move item to empty dropSlot
                transform.SetParent(dropSlot.transform);
                dropSlot.currentItem = gameObject;
                originalSlot.currentItem = null;
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                //originalSlot.currentItem.transform.SetParent(dropSlot.transform);// Move the item currently in the drop slot back to the original slot //
                //dropSlot.currentItem = null; // Clear the original slot if it was empty
                //dropSlot.currentItem = originalSlot.currentItem; // Move the item from the drop slot back to the original slot
                //GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in its new slot or original position
            }
        }
        else
        {
            // if where we/re dropping is not within inventory
            if (!IsWithinInventory(eventData.position)) // Check if the drop position is outside the inventory bounds
            {
                //drop item
                DropItem(originalSlot); // Call the method to drop the item at a random position near the player

            }
            else
            {
                
                transform.SetParent(originalParent); // Move the item back to its original parent if it was not dropped on a slot
                GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in its new slot or original position
            } 
        }
    }

    bool IsWithinInventory(Vector2 mousePosition)
    {
        if (originalParent == null || originalParent.parent == null)
            return false;

        RectTransform inventoryRect = originalParent.parent.GetComponent<RectTransform>();
        return inventoryRect != null && RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition);


        //RectTransform inventoryRect =  originalParent.parent.GetComponent<RectTransform>(); // Get the RectTransform of the inventory panel 
        //return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition); // Check if the mouse position is within the bounds of the inventory panel
    }

    void DropItem(Slot originalSlot)
    {

        Item item = GetComponent<Item>(); // Get the Item component from the dragged item
        int quantity = item.quantity; // Get the quantity of the item being dropped

        if (quantity > 1) // If the item has a quantity greater than 1
        {
            item.RemoveFromStack(); // Remove one from the stack

            transform.SetParent(originalParent); // Move the item back to its original parent slot
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in its original slot
        
            quantity = 1; // Set the quantity to 1 for the dropped item
        }
        else
        {
            originalSlot.currentItem = null;   // Clear the current item in the original slot
        }

        //Find player
        Transform playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform; // Find the player GameObject by its tag
        if (playerTransform == null)
        {
            Debug.LogError("Missing 'Player' Tag");
            return; // Exit if the player is not found
        }

        //Random drop position
        Vector2 dropOffset = Random.insideUnitCircle.normalized * Random.Range(minDropDistance, maxDropDistance); // Generate a random drop position within the specified distance
        Vector2 dropPosition = (Vector2)playerTransform.position + dropOffset; // Calculate the final drop position based on the player's position and the random offset

        //Instantiate the item at the drop position              
        GameObject dropItem =  Instantiate(gameObject, dropPosition, Quaternion.identity); // Instantiate a new instance of the item at the calculated drop position with no rotation
        Item droppedItem = dropItem.GetComponent<Item>(); // Get the Item component from the dropped item
        droppedItem.quantity = 1; // Set the quantity of the dropped item to 1

        dropItem.GetComponent<BounceEffect>().StartBounce(); // Start the bounce effect on the dropped item

        //Destroy the UI one
        if(quantity <= 1 && originalSlot.currentItem == null)
        {
            Destroy(gameObject); // Destroy the UI representation of the item after dropping it
        }

        InventoryController.Instance.RebuildItemCounts(); // Rebuild the item counts in the inventory after dropping the item
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Right) // Check if the right mouse button was clicked
        {
            //split stack
            SplitStack(); // Call the method to split the item stack
        }
    }

    private void SplitStack()
    {
        Item item = GetComponent<Item>();// Get the Item component from the dragged item
        if (item == null)
        {
            Debug.LogWarning("SplitStack gagal: item null");
            return;
        }
        if (item.quantity <= 1)
        {
            Debug.LogWarning("SplitStack gagal: jumlah terlalu kecil");
            return;
        }


        int splitAmount = item.quantity / 2; // Calculate the amount to split from the stack
        if (splitAmount < 0) return; // Exit if the split amount is negative
    
        item.RemoveFromStack(splitAmount); // Remove the split amount from the original item stack

        GameObject newItem = item.CloneItem(splitAmount); // Create a new item with the split amount

        if(inventoryController == null || newItem == null)
        {
            return; // Exit if the inventory controller or new item is null
        }

        foreach(Transform slotTransform in inventoryController.inventoryPanel.transform) // Loop through each slot in the inventory panel
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot transform
            if (slot != null && slot.currentItem == null) // Check if the slot is empty
            {
                slot.currentItem = newItem; // Assign the new item to the slot
                newItem.transform.SetParent(slot.transform); // Move the new item to the empty slot
                newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the new item in the slot
                return; // Exit after placing the new item in the inventory
            }
        }

        //No empty slot - return to stack
        item.AddToStack(splitAmount); // If no empty slot is found, add the split amount back to the original item stack
        Destroy(newItem); // Destroy the new item since it could not be placed in the inventory
    }
}
