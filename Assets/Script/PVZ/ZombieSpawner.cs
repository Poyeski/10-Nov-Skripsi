using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public Transform[] spawnpoints;
    public GameObject zombie;

    public ZombieTypeProb[] zombieTypes;
    private List<ZombieType> probList = new List<ZombieType>();

    [Header("Debug Settings")]
    public bool enableDebug = false; // toggle untuk debug

    private void Start()
    {
        InvokeRepeating("SpawnZombie", 2, 5);
    
        foreach(ZombieTypeProb zom in zombieTypes)
        {
            for(int i = 0; i < zom.probability; i++)
            {
                probList.Add(zom.type);
            }
        }
    }

    void SpawnZombie()
    {
        int r = Random.Range(0, spawnpoints.Length);
        GameObject myZombie = Instantiate(zombie, spawnpoints[r].position, Quaternion.identity);
        myZombie.GetComponent<Zombie>().type = probList[Random.Range(0, probList.Count)];

        if (enableDebug)
        {
            Debug.Log($"[ZombieSpawner] Spawned at index {r}, name: {spawnpoints[r].name}");
        }
    }


}

[System.Serializable]
public class ZombieTypeProb
{
    public ZombieType type;
    public float probability;
}
