using UnityEngine;

public class CoreBootstrapper : MonoBehaviour
{
    [Header("Drag ke sini root yang ingin di-DDOL")]
    public Transform[] rootsToPersist; // contoh: Systems, UI, PlayerRoot

    private static bool initialized = false;

    private void Awake()
    {

        if (initialized)
        {
            Destroy(gameObject); // hindari duplikasi DDOL
            return;
        }
        initialized = true;

        // Jadikan semua root persistent (DDOL)
        if (rootsToPersist != null)
        {
            foreach (var t in rootsToPersist)
                if (t != null) DontDestroyOnLoad(t.gameObject);
        }
        // Bootstrapper sendiri juga persistent (opsional)
        DontDestroyOnLoad(gameObject);
    }
}
