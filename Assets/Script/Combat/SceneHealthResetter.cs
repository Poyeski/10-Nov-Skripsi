using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneHealthResetter : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerAimWeapon player = FindObjectOfType<PlayerAimWeapon>();
        if (player != null)
        {
            player.ResetHealth();
        }
    }
}

