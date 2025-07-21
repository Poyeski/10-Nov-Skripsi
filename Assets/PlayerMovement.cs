using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField]private float moveSpeed = 5f; // Speed of the player movement
    //sererialized field allows you to set this value in the Unity Inspector
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private Vector2 moveInput; // Stores the movement input

    private Animator animator; // Reference to the Animator component (if needed for animations)


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component attached to the player
        animator = GetComponent<Animator>(); // Get the Animator component attached to the player (if you have animations)
    }

    //Update is called once per frame
    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed; // Set the velocity of the Rigidbody2D based on input and speed
    }

    // This method is called when the player moves using the Input System
    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking", true); // Set the animator parameter to true when moving

        if (context.canceled)
        {
            animator.SetBool("isWalking", false); // Set the animator parameter to false when not moving
            animator.SetFloat("LastInputX", moveInput.x); // Store the last horizontal input value for animations
            animator.SetFloat("LastInputY", moveInput.y); // Store the last vertical input value for animations
        }

        moveInput = context.ReadValue<Vector2>(); // Read the movement input from the Input System
        Debug.Log("moveInput received: " + moveInput); // Print input when received
        animator.SetFloat("InputX", moveInput.x); // Set the horizontal input value for animations
        animator.SetFloat("InputY", moveInput.y); // Set the vertical input value for animations

    }

  
}