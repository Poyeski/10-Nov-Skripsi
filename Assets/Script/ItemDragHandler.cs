using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    public float minDropDistance = 2f; // Minimum distance required to drop the item outside the inventory
    public float maxDropDistance = 3f; // Maximum distance allowed to drop the item outside the inventory

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        // This method is called when the user starts dragging the item
        originalParent = transform.parent;// Store the original parent of the item being dragged
        transform.SetParent(transform.root);// Move the item to the root of the canvas to avoid being blocked by other UI elements
        canvasGroup.blocksRaycasts = false; // Disable raycast blocking to allow other UI elements to receive events while dragging
        canvasGroup.alpha = 0.6f; // Make the item semi-transparent while dragging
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
        
        Slot originalSlot = originalParent.GetComponent<Slot>(); // Get the original slot where the item was before dragging


        if (dropSlot != null)           
        {
            //swap items between slots
            if (dropSlot.currentItem != null)
            {
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);// Move the item currently in the drop slot back to the original slot
                originalSlot.currentItem = dropSlot.currentItem; // Move the item from the drop slot back to the original slot
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the original slot
            }
            else
            {
                originalSlot.currentItem = null; // Clear the original slot if it was empty

            }

            //move item into the drop slot
            transform.SetParent(dropSlot.transform); // Move the dragged item to the drop slot
            dropSlot.currentItem = gameObject; // Assign the dragged item to the drop slot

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
            } 
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in its new slot or original position
    }

    bool IsWithinInventory(Vector2 mousePosition)
    {
        RectTransform inventoryRect =  originalParent.parent.GetComponent<RectTransform>(); // Get the RectTransform of the inventory panel 
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition); // Check if the mouse position is within the bounds of the inventory panel
    }

    void DropItem(Slot originalSlot)
    {
        originalSlot.currentItem = null; // Clear the current item in the original slot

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
        dropItem.GetComponent<BounceEffect>().StartBounce(); // Start the bounce effect on the dropped item


        //Destroy the UI one
        Destroy(gameObject); // Destroy the UI representation of the item after dropping it

    }



}
