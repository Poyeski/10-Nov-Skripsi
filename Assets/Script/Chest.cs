using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    public bool IsOpened{get; private set; } // Indicates if the chest has been opened
    public string ChestID { get; private set; } // Unique identifier for the chest
    public GameObject itemPrefab; // The item that will be spawned when the chest is opened
    public Sprite openedSprite; //  The sprite to display when the chest is opened


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChestID ??= GlobalHelper.GenerateUniqueID(gameObject); // Generate a unique ID for the chest if not already set
    }
   

    // IInteractable
    public bool CanInteract()
    {
        return !IsOpened; // Can interact with the chest if it is not opened
    }

    public void Interact()
    {
        if (!CanInteract()) return; // If the chest is already opened, do nothing
        //OpenChest
        OpenChest(); // Open the chest and drop the item
    }

    private void OpenChest()
    {
        //SetOpened
        SetOpened(true); // Mark the chest as opened
        SoundEffectManager.Play("Chest");// Play the chest opening sound effect

        //DropItem
        if (itemPrefab)
        {
            // Instantiate the item at the chest's position
            GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
            droppedItem.GetComponent<BounceEffect>().StartBounce();// Start the bounce effect on the dropped item
        }
    }

    public void SetOpened(bool opened)
    {
       
        if(IsOpened = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedSprite; // Change the sprite to the opened state
        }
    }
}
