using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTeleporterDebug : MonoBehaviour
{
    [Header("Nama Scene Tujuan")]
    public string targetScene = "F_Soal";

    public void TeleportToScene()
    {
        if (!string.IsNullOrEmpty(targetScene))
        {
            Debug.Log($"[DEBUG] Teleport ke scene: {targetScene}");
            SceneManager.LoadScene(targetScene);
        }
        else
        {
            Debug.LogWarning("Nama scene belum diisi!");
        }
    }
}
