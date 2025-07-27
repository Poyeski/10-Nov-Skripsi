using UnityEngine;

// This class is a global helper that can be used to store global variables or methods that need to be accessed throughout the game.
public static class GlobalHelper
{
    public static string GenerateUniqueID(GameObject obj)
    {
        // Generate a unique identifier for the object based on its scene name and position.
        return $"{obj.scene.name}_{obj.transform.position.x}_{obj.transform.position.y}"; //example => chest_3_4
    }
}
