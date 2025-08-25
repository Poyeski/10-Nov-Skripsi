using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ZombieSpawnData
{
    public ZombieType zombieType;
    public int count = 5;
    public float spawnInterval = 2f;
}

[System.Serializable]
public class WaveConfig
{
    public ZombieType firstZombie;
    public List<ZombieSpawnData> zombies;
    public bool spawnAllLanes = false;
}

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawn Points per Lane")]
    public Transform[] spawnPoints;

    [Header("Wave Settings")]
    public List<WaveConfig> waveConfigs;
    private int currentWave = 0;

    private bool spawningWave = false;

    public void SpawnWave(int overrideCount = -1)
    {
        if (currentWave < waveConfigs.Count)
        {
            Debug.Log($"[Spawner] Starting wave {currentWave + 1}");
            StartCoroutine(SpawnWaveRoutine(waveConfigs[currentWave], overrideCount));
            currentWave++;
        }
        else
        {
            Debug.Log("[Spawner] Semua wave selesai.");
        }
    }

    private IEnumerator SpawnWaveRoutine(WaveConfig wave, int overrideCount)
    {
        spawningWave = true;

        // 1. Spawn gatekeeper
        GameObject gatekeeper = null;
        if (wave.firstZombie != null)
        {
            yield return SpawnZombie(wave.firstZombie, RandomLane(), obj => gatekeeper = obj);
            if (gatekeeper != null)
                yield return new WaitUntil(() => gatekeeper == null); // tunggu gatekeeper mati
        }

        // 2. Spawn zombie lain
        foreach (var data in wave.zombies)
        {
            int count = (overrideCount > 0) ? overrideCount : data.count;

            for (int i = 0; i < count; i++)
            {
                int lane = wave.spawnAllLanes ? i % spawnPoints.Length : RandomLane();
                yield return SpawnZombie(data.zombieType, lane);
                yield return new WaitForSeconds(data.spawnInterval);
            }
        }

        spawningWave = false;
        Debug.Log("[Spawner] Wave selesai spawn.");
    }

    private int RandomLane()
    {
        return Random.Range(0, spawnPoints.Length);
    }

    private IEnumerator SpawnZombie(ZombieType type, int lane, System.Action<GameObject> onSpawned = null)
    {
        if (type != null && type.prefab != null && lane < spawnPoints.Length)
        {
            GameObject zombieObj = Instantiate(type.prefab, spawnPoints[lane].position, Quaternion.identity);

            // assign data ke komponen
            Zombie zombieComp = zombieObj.GetComponent<Zombie>();
            if (zombieComp != null)
                zombieComp.type = type;

            if (zombieObj.tag != "Zombie")
                zombieObj.tag = "Zombie";

            onSpawned?.Invoke(zombieObj);
        }
        else
        {
            Debug.LogWarning("[Spawner] ZombieType / Prefab null, atau lane invalid.");
        }

        yield return null;
    }
}




//using System.Collections.Generic;
//using JetBrains.Annotations;
//using UnityEngine;
//using UnityEngine.UI;

//public class ZombieSpawner : MonoBehaviour
//{
//    [Header("Spawner Settings")]
//    public Transform[] spawnpoints;
//    public GameObject zombie;

//    public ZombieTypeProb[] zombieTypes;
//    private List<ZombieType> probList = new List<ZombieType>();

//    [Header("Debug Settings")]
//    public bool enableDebug = false; // toggle untuk debug

//    public int zombieMax;
//    public int zombiesSpawned;

//    public float zombieDelay = 5;

//    public Slider progressBar;
//    private void Start()
//    {
//        InvokeRepeating("SpawnZombie", 15, zombieDelay);

//        foreach(ZombieTypeProb zom in zombieTypes)
//        {
//            for(int i = 0; i < zom.probability; i++)
//            {
//                probList.Add(zom.type);
//            }
//        }

//        progressBar.maxValue = zombieMax;
//    }

//    private void Update()
//    {
//      progressBar.value = zombiesSpawned;
//    }

//    void SpawnZombie()
//    {
//        if (PauseController.IsGamePaused) return; // <<< hentikan spawn saat pause

//        if (zombiesSpawned >= zombieMax)
//            return;
//        zombiesSpawned++;
//        int r = Random.Range(0, spawnpoints.Length);
//        GameObject myZombie = Instantiate(zombie, spawnpoints[r].position, Quaternion.identity);
//        myZombie.GetComponent<Zombie>().type = probList[Random.Range(0, probList.Count)];

//        if (enableDebug)
//            Debug.Log($"[ZombieSpawner] Spawned at index {r}, name: {spawnpoints[r].name}");

//        if (zombiesSpawned >= zombieMax)
//        {
//            myZombie.GetComponent<Zombie>().LastZombie = true;
//        }
//    }
//}

//[System.Serializable]
//public class ZombieTypeProb
//{
//    public ZombieType type;
//    public float probability;
//}
