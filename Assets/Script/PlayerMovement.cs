using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; // Speed of the player movement   
    //    |
    //    -> This script handles player movement using Unity's Input System
    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private Vector2 moveInput; // Input vector for movement
    private Animator animator; // Reference to the Animator component for animations

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();// Initialize the Rigidbody2D component
        animator = GetComponent<Animator>(); // Initialize the Animator component

    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed; // Set the velocity based on input and speed
    }

    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking", true); // Update animation state based on movement

        if (context.canceled)
        {
            // If the input is canceled, stop the movement
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x); // Store the last horizontal input for animation
            animator.SetFloat("LastInputY", moveInput.y); // Store the last vertical input for animation

            //moveInput = Vector2.zero; // Reset the input vector
            //return;
        }

        moveInput = context.ReadValue<Vector2>(); // Read the input value from the context

        animator.SetFloat("InputX", moveInput.x); // Set the horizontal input for animation
        animator.SetFloat("InputY", moveInput.y); // Set the vertical input for animation
    }
}
