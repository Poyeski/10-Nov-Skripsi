using UnityEngine;

public class PauseController : MonoBehaviour
{
    public static bool IsGamePaused { get; private set; } = false; // Static property to check if the game is paused
    
    public static void SetPause(bool pause)
    {
        IsGamePaused = pause; // Set the pause state
        //Time.timeScale = pause ? 0f : 1f; // Pause or resume the game by adjusting the time scale
    }
}

