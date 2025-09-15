using System.Collections;
using UnityEngine;

public class WaypointMover : MonoBehaviour
{
    public Transform waypointParent; // Parent object containing waypoints
    public float moveSpeed = 2f; // Speed of movement
    public float waitTime = 2f; // Time to wait at each waypoint
    public bool loopWaypoints = true; // Whether to loop through waypoints

    private Transform[] waypoints; // Array of waypoints
    private int currentWaypointIndex = 0; // Index of the current waypoint
    private bool isWaiting;// Whether the mover is currently waiting at a waypoint

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waypoints = new Transform[waypointParent.childCount]; // Initialize waypoints array based on the number of children in the parent 

        for (int i = 0; i < waypointParent.childCount; i++)
        {
            waypoints[i] = waypointParent.GetChild(i); // Populate the waypoints array with child transforms
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseController.IsGamePaused || isWaiting) // Check if the game is paused or if currently waiting
        {
            return; // Skip movement if paused or waiting
        }

        //MoveToWayPoint
        //MoveToWayPoint();// Move towards the current waypoint
    }

    //void MoveToWayPoint()
    //{
    //    Transform target = waypoints[currentWaypointIndex]; // Get the current target waypoint
    //    transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime); // Move towards the target waypoint

    //    if (Vector2.Distance(transform.position, target.position) < 0.1f) // Check if close enough to the target waypoint
    //    {
    //        //WaitAtWayPoint
    //        StartCoroutine(WaitAtWayPoint()); // Start waiting at the waypoint
    //    }
    //}

    IEnumerator WaitAtWayPoint()
    {
        isWaiting = true; // Set waiting state to true
        yield return new WaitForSeconds(waitTime); // Wait for the specified time at the waypoint

        // If looping is enabled: increment currentWaypointIndex and wrap around if necessary
        // If not looping: increment currentWaypointIndex but do not exceed the last waypoint
        currentWaypointIndex = loopWaypoints ? (currentWaypointIndex + 1) % waypoints.Length : Mathf.Min(currentWaypointIndex + 1, waypoints.Length - 1); // Update the current waypoint index, looping if necessary

        isWaiting = false; // Set waiting state to false
    }
}
