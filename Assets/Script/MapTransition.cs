using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] BoxCollider2D mapBoundary; // Reference to the BoxCollider2D component that defines the map boundary  
    CinemachineConfiner2D confiner; // Reference to the CinemachineConfiner2D component for camera confinement  
    [SerializeField] Direction direction;
    [SerializeField] Transform TeleportTargetPosition; //
    [SerializeField] float additivePos = 2f;
    enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        Teleport
    }

    private void Awake()
    {
        confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // When the player enters the trigger, set the map boundary for the Cinemachine confiner  
            confiner.BoundingShape2D = mapBoundary;
            confiner.InvalidateCache(); // Corrected method name to invalidate the bounding shape cache  
            UpdatePlayerPosition(collision.gameObject); // Update the player's position based on the direction of the transition  
        
            MapController_Manual.Instance?.HighlighArea(mapBoundary.name); // Highlight the area on the map based on the map boundary name
            MapController_Dynamic.Instance?.UpdateCurrentArea(mapBoundary.name); // Generate the map based on the current area


        }
    }

    private void UpdatePlayerPosition(GameObject player)
    {
        if(direction == Direction.Teleport)
        {
            player.transform.position = TeleportTargetPosition.position; // Teleport the player to the target position
            return;
        }


        Vector3 newPos = player.transform.position;

        switch (direction)
        {
            case Direction.Up:
                newPos.y += additivePos; // 
                break;

            case Direction.Down:
                newPos.y -= additivePos;
                break;

            case Direction.Left:
                newPos.x -= additivePos;
                break;

            case Direction.Right:
                newPos.x += additivePos;
                break;
        }

        player.transform.position = newPos;
    }
}
