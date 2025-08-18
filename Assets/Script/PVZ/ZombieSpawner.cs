using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public Transform[] spawnpoints;
    public GameObject zombie;

    [Header("Debug Settings")]
    public bool enableDebug = false; // toggle untuk debug

    private void Start()
    {
        InvokeRepeating("SpawnZombie", 2, 5);
    }

    void SpawnZombie()
    {
        int r = Random.Range(0, spawnpoints.Length);
        GameObject myZombie = Instantiate(zombie, spawnpoints[r].position, Quaternion.identity);

        if (enableDebug)
        {
            Debug.Log($"[ZombieSpawner] Spawned at index {r}, name: {spawnpoints[r].name}");
        }
    }
}
