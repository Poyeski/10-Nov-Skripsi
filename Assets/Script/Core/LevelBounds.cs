using UnityEngine;

public class LevelBounds : MonoBehaviour
{
    public static LevelBounds Instance { get; private set; }
    [Tooltip("Collider 2D untuk Confiner. Kosongkan jika ingin auto-detect (nama 'MapBounds').")]
    public Collider2D confinerShape;

    [Header("Core Settings")]
    [Tooltip("Centang ini kalau LevelBounds ini yang jadi utama di scene.")]
    [SerializeField] private bool isPrimaryBounds = false;

    private void Awake()
    {
        // kalau sudah ada instance, jangan timpa
        if (Instance != null && Instance != this) return;

        // kalau bukan primary, skip
        if (!isPrimaryBounds) return;

        Instance = this;

        if (confinerShape == null)
        {
            var go = GameObject.Find("MapBounds");
            if (go) confinerShape = go.GetComponent<Collider2D>();
        }
    }

}