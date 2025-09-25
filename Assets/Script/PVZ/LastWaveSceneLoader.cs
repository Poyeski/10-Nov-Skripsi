using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class LastWaveSceneLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    public string nextSceneName;
    public string nextSpawnId;

    [Header("Layer Settings")]
    public string targetLayerName = "Target";

    private int targetLayer;
    private PVZ.WaveManager waveManager;
    private bool sceneLoaded = false;

    void Start()
    {
        waveManager = FindObjectOfType<PVZ.WaveManager>();
        if (waveManager == null)
        {
            Debug.LogError("[LastWaveSceneLoader] WaveManager tidak ditemukan di scene!");
        }

        targetLayer = LayerMask.NameToLayer(targetLayerName);
        if (targetLayer == -1)
        {
            Debug.LogError($"[LastWaveSceneLoader] Layer '{targetLayerName}' tidak ditemukan! Pastikan sudah dibuat di Project Settings > Tags & Layers.");
        }
        else
        {
            Debug.Log($"[LastWaveSceneLoader] Target layer index = {targetLayer}");
        }
    }

    void Update()
    {
        if (sceneLoaded) return;

        if (waveManager != null && IsAllWavesCompleted())
        {
            var zombies = GameObject.FindGameObjectsWithTag("Zombie");
            int validCount = zombies.Count(z => z.layer == targetLayer && z.activeInHierarchy);

            Debug.Log($"[LastWaveSceneLoader] Cek zombie: {validCount} unit tersisa di layer '{targetLayerName}'.");

            if (validCount == 0)
            {
                sceneLoaded = true;

                TravelContext.TargetSpawnId = nextSpawnId;
                TravelContext.UseSpawnOverride = !string.IsNullOrEmpty(nextSpawnId);

                Debug.Log($"[LastWaveSceneLoader] Semua zombie di tag 'Zombie' + layer '{targetLayerName}' sudah mati. Load '{nextSceneName}' ke spawn '{nextSpawnId}'");

                SceneManager.LoadScene(nextSceneName);
            }
        }
        else if (waveManager == null)
        {
            Debug.LogWarning("[LastWaveSceneLoader] WaveManager masih null, tidak bisa cek wave.");
        }
    }

    private bool IsAllWavesCompleted()
    {
        if (waveManager == null || waveManager.waveConfigs == null) return false;

        int current = GetCurrentWaveIndex();
        int total = waveManager.waveConfigs.Count;
        bool completed = total <= current;

        Debug.Log($"[LastWaveSceneLoader] Wave progress: {current}/{total}, completed={completed}");
        return completed;
    }

    private int GetCurrentWaveIndex()
    {
        var field = typeof(PVZ.WaveManager).GetField("currentWave",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        if (field != null)
        {
            int value = (int)field.GetValue(waveManager);
            Debug.Log($"[LastWaveSceneLoader] currentWave = {value}");
            return value;
        }

        Debug.LogError("[LastWaveSceneLoader] Field 'currentWave' tidak ditemukan lewat refleksi.");
        return -1;
    }
}
