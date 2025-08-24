using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public Transform[] spawnpoints;
    public GameObject zombie;

    public ZombieTypeProb[] zombieTypes;
    private List<ZombieType> probList = new List<ZombieType>();

    [Header("Debug Settings")]
    public bool enableDebug = false; // toggle untuk debug

    public int zombieMax;
    public int zombiesSpawned;

    public float zombieDelay = 5;

    public Slider progressBar;
    private void Start()
    {
        InvokeRepeating("SpawnZombie", 15, zombieDelay);
    
        foreach(ZombieTypeProb zom in zombieTypes)
        {
            for(int i = 0; i < zom.probability; i++)
            {
                probList.Add(zom.type);
            }
        }

        progressBar.maxValue = zombieMax;
    }

    private void Update()
    {
      progressBar.value = zombiesSpawned;
    }

    void SpawnZombie()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan spawn saat pause

        if (zombiesSpawned >= zombieMax)
            return;
        zombiesSpawned++;
        int r = Random.Range(0, spawnpoints.Length);
        GameObject myZombie = Instantiate(zombie, spawnpoints[r].position, Quaternion.identity);
        myZombie.GetComponent<Zombie>().type = probList[Random.Range(0, probList.Count)];

        if (enableDebug)
            Debug.Log($"[ZombieSpawner] Spawned at index {r}, name: {spawnpoints[r].name}");

        if (zombiesSpawned >= zombieMax)
        {
            myZombie.GetComponent<Zombie>().LastZombie = true;
        }
    }
}

[System.Serializable]
public class ZombieTypeProb
{
    public ZombieType type;
    public float probability;
}
