using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class ConfinerBinder : MonoBehaviour
{
    [Tooltip("Confiner 2D yang ada di Core (DDOL)")]
    public CinemachineConfiner2D confiner2D;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (confiner2D == null) return;

        // Ambil collider dari LevelBounds di level baru
        var bounds = LevelBounds.Instance;
        if (bounds != null && bounds.confinerShape != null)
        {
            confiner2D.BoundingShape2D = bounds.confinerShape;
            // Beberapa versi Cinemachine perlu cache invalidation setelah ganti shape:
            try { confiner2D.InvalidateCache(); } catch { /* older versions */ }
            Debug.Log($"[ConfinerBinder] Set bounding shape: {bounds.confinerShape.name} (scene: {scene.name})");
        }
        else
        {
            Debug.LogWarning("[ConfinerBinder] Tidak menemukan LevelBounds atau confinerShape di scene: " + scene.name);
            confiner2D.BoundingShape2D = null;
        }
    }
}
