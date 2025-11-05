using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    // The interactable object currently in range
    private IInteractable interactableInRange = null; //closest interactable
    public GameObject interactionIcon; // Icon to show when an interactable is in range


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactionIcon.SetActive(false); // Initially hide the interaction icon

    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        // Check if the context is performed (i.e., the interaction button was pressed)
        if (context.performed)
        {
            interactableInRange?.Interact(); // Call the Interact method on the interactable
            if (!interactableInRange.CanInteract())
            {
                interactionIcon.SetActive(false); // Hide the interaction icon if the interactable cannot be interacted with
            }
        }

        Debug.Log("Interaction Detected"); // Log interaction detection for debugging purposes
    }
    
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IInteractable interactable) && interactable.CanInteract())
        {
            interactableInRange = interactable; // Set the interactable in range
            interactionIcon.SetActive(true); // Show the interaction icon when an interactable is in range
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange) 
        {
            interactableInRange = null; // Clear the interactable in range
            interactionIcon.SetActive(false); // Hide the interaction icon when no interactable is in range
        }
    }

}
