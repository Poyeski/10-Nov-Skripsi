using UnityEngine;
using UnityEngine.SceneManagement;



public static class TravelContext
{
    // Diisi sebelum pindah ke scene gameplay pertama
    public static string TargetSpawnId;
    public static bool UseSpawnOverride;
}

[RequireComponent(typeof(Collider2D))]
public class ScenePortal : MonoBehaviour
{
    [Header("Destination")]
    public string sceneName;     // nama scene tujuan (Build Settings)
    public string spawnId;       // ID spawn di scene tujuan (contoh: "FromPort", "FromHQ")

    [Header("Behavior")]
    public string playerTag = "Player";
    public bool useTrigger = true;     // true: pindah saat masuk trigger
    public bool saveBeforeLoad = true; // opsional

    private void Reset()
    {
        var col3D = GetComponent<Collider2D>();
        if (col3D) col3D.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (useTrigger && other.CompareTag(playerTag)) UsePortal();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (useTrigger && other.CompareTag(playerTag)) UsePortal();
    }

    // bisa dipanggil manual (input E, tombol UI, dsb.)
    public void UsePortal()
    {
        if (string.IsNullOrEmpty(sceneName)) return;

        TravelContext.TargetSpawnId = spawnId;
        TravelContext.UseSpawnOverride = !string.IsNullOrEmpty(spawnId);

        Debug.Log($"[Portal] To '{sceneName}' spawnId='{spawnId}' override={TravelContext.UseSpawnOverride}");
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}