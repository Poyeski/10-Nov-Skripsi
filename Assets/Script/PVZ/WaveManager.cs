using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class WaveZombie
{
    public ZombieType type;          // Type zombie (SO)
    public float spawnRate = 2f;     // Delay antar spawn zombie tipe ini
    public bool firstSpawn = false;  // Apakah zombie ini harus spawn pertama kali di wave
}

[System.Serializable]
public class Wave
{
    public string waveName = "Wave";
    public List<WaveZombie> zombies;    // List tipe zombie
    public float waveStartDelay = 2f;   // Delay sebelum wave mulai
    public int totalZombies = 5;        // Total zombie yang ingin spawn di wave
}

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    public List<Wave> waves;
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public Slider progressBar;
    public RectTransform flagPrefab;
    public Transform flagParent;
    public bool debugLogs = true;

    private int currentWaveIndex = -1;
    private int zombiesKilled = 0;
    private int totalZombiesInWave = 0;

    void Start()
    {
        SetupFlags();
        StartCoroutine(StartNextWave());
    }

    void SetupFlags()
    {
        if (flagPrefab == null || flagParent == null || waves.Count == 0) return;

        for (int i = 0; i < waves.Count; i++)
        {
            RectTransform flag = Instantiate(flagPrefab, flagParent);
            float normalizedPos = i / (float)(waves.Count - 1);
            flag.anchorMin = new Vector2(1f - normalizedPos, flag.anchorMin.y);
            flag.anchorMax = new Vector2(1f - normalizedPos, flag.anchorMax.y);
            flag.anchoredPosition = Vector2.zero;
            flag.name = $"Flag_{i + 1}";
        }
    }

    IEnumerator StartNextWave()
    {
        currentWaveIndex++;
        if (currentWaveIndex >= waves.Count)
        {
            if (debugLogs) Debug.Log("[WaveManager] Semua wave selesai!");
            yield break;
        }

        Wave currentWave = waves[currentWaveIndex];
        zombiesKilled = 0;
        totalZombiesInWave = currentWave.totalZombies;

        if (debugLogs)
            Debug.Log($"[WaveManager] Wave {currentWaveIndex + 1} ({currentWave.waveName}) starting in {currentWave.waveStartDelay} sec...");

        yield return new WaitForSeconds(currentWave.waveStartDelay);

        int spawnedCount = 0;

        // Spawn firstSpawn
        WaveZombie first = currentWave.zombies.Find(z => z.firstSpawn);
        if (first != null)
        {
            yield return StartCoroutine(SpawnZombie(first));
            spawnedCount++;
        }

        // Spawn sisanya
        List<WaveZombie> availableZombies = new List<WaveZombie>(currentWave.zombies);
        if (first != null) availableZombies.Remove(first);

        while (spawnedCount < totalZombiesInWave)
        {
            if (availableZombies.Count == 0)
                availableZombies.AddRange(currentWave.zombies); // reset list

            WaveZombie z = availableZombies[Random.Range(0, availableZombies.Count)];

            yield return StartCoroutine(SpawnZombie(z));
            spawnedCount++;
        }

        // Tunggu semua zombie mati sebelum wave berikut
        int safetyCounter = 0;
        while (FindObjectsOfType<Zombie>().Length > 0 && safetyCounter < 10000)
        {
            UpdateProgressBar();
            yield return null;
            safetyCounter++;
        }

        if (safetyCounter >= 10000)
            Debug.LogWarning("WaveManager: Possible zombie infinite loop detected!");

        UpdateProgressBar(true);

        StartCoroutine(StartNextWave());
    }

    IEnumerator SpawnZombie(WaveZombie waveZombie)
    {
        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];

        if (debugLogs)
            Debug.Log($"[WaveManager] Spawning {waveZombie.type.name} at {spawn.name}");

        GameObject zObj = Instantiate(zombiePrefab, spawn.position, Quaternion.identity);
        Zombie z = zObj.GetComponent<Zombie>();
        if (z != null) z.type = waveZombie.type;

        ZombieDeathWatcher watcher = zObj.AddComponent<ZombieDeathWatcher>();
        watcher.manager = this;

        yield return new WaitForSeconds(waveZombie.spawnRate);
    }

    public void OnZombieKilled()
    {
        zombiesKilled++;
        UpdateProgressBar();
    }

    void UpdateProgressBar(bool forceFull = false)
    {
        if (progressBar == null) return;
        progressBar.value = forceFull ? 1f : Mathf.Clamp01((float)zombiesKilled / totalZombiesInWave);
    }
}

public class ZombieDeathWatcher : MonoBehaviour
{
    public WaveManager manager;
    private Zombie z;

    void Start()
    {
        z = GetComponent<Zombie>();
    }

    void Update()
    {
        if (z != null && z.dead)
        {
            manager.OnZombieKilled();
            Destroy(this);
        }
    }
}
