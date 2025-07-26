using System.Collections;
using UnityEngine;

public class BounceEffect : MonoBehaviour
{
    public float bounceHeight = 0.3f; // Height of the bounce effect
    public float bounceDuration = 0.5f; // Duration of the bounce effect
    public float bounceCount = 2; // Number of bounces

    public void StartBounce()
    {
        // call couroutine to start the bounce effect
        StartCoroutine(BounceHandler()); // Start the BounceHandler coroutine to initiate the bounce effect on the object

    }

    private IEnumerator BounceHandler()
    {
        Vector3 startPosistion = transform.position; // Store the initial position of the object
        float localHeight = bounceHeight;
        float localDuration = bounceDuration;

        for (int i = 0; i < bounceCount; i++)
        {
            yield return Bounce(startPosistion, localHeight, localDuration / 2); // Call the Bounce coroutine to perform the bounce effect
            //another courutine to handle the bounce effect
            localHeight *= 0.5f; // Reduce the height for each bounce
            localDuration *= 0.8f; // Reduce the duration for each bounce
        
        }

        transform.position = startPosistion; // Reset the object's position to the initial position

    }

    private IEnumerator Bounce( Vector3 start, float height, float duration)
    {
        Vector3 peak = start + Vector3.up * height; // Calculate the peak position of the bounce
        float elapsedTime = 0f; // Initialize elapsed time

        //move upwards

        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(start, peak, elapsedTime / duration); // Move the object towards the peak position
            elapsedTime += Time.deltaTime; // Increment elapsed time
            yield return null; // Wait for the next frame
        }

        elapsedTime = 0f; // Reset elapsed time for the downward movement


        // move downwards

        while (elapsedTime < duration)
        {
           transform.position = Vector3.Lerp(peak, start, elapsedTime / duration); // Move the object towards the peak position
            elapsedTime += Time.deltaTime; // Increment elapsed time
            yield return null; // Wait for the next frame
        }
    }
}
