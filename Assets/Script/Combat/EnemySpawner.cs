using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Limits")]
    public int maxEnemyPerSpawner = 1; // maksimal musuh dari spawner ini saja

    [Header("Spawner Settings")]
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 5f;
    public int maxEnemyCount = 1; // jumlah maksimum enemy aktif di scene

    private float timer;

    private readonly List<GameObject> spawnedEnemies = new();

    private void Update()
    {
        // Hapus musuh yang sudah di-destroy dari list
        spawnedEnemies.RemoveAll(e => e == null);

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            // Hitung jumlah musuh hidup & cek SaveController
            int aliveCount = spawnedEnemies.Count(e =>
            {
                if (e == null) return false;
                New2EnemyController ctrl = e.GetComponent<New2EnemyController>();
                if (ctrl == null) return false;

                return SaveController.Instance == null || !SaveController.Instance.GetEnemyState(ctrl.enemyID)?.isDead == true;
            });

            if (aliveCount < maxEnemyPerSpawner)
            {
                SpawnEnemy();
            }

            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab != null && spawnPoint != null)
        {
            GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            // pastikan prefab punya tag Enemy
            enemy.tag = "Enemy";

            spawnedEnemies.Add(enemy);
        }
    }
}

//int CountActiveEnemies()
//    {
//        return GameObject.FindGameObjectsWithTag("Enemy").Length;
//    }
//}
