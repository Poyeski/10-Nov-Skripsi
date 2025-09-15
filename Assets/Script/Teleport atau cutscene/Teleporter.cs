using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour
{
    public string nextScene;
    public string requiredQuest;

    public enum QuestRequirementType { None, Active, Completed }
    public QuestRequirementType questRequirement = QuestRequirementType.None;

    [Header("Teleport Settings")]
    public string targetSpawnPoint; // NEW

    [Header("Debug Settings")]
    public bool enableDebug = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (enableDebug) Debug.Log($"[Teleporter] Player masuk trigger {gameObject.name}");

        if (CheckQuestCondition())
        {
            if (enableDebug) Debug.Log("[Teleporter] Quest OK → teleport ke " + nextScene);

            SaveController.Instance.nextSpawnPoint = targetSpawnPoint; // simpan ID spawn point
           
            SaveController.Instance.SaveGame();
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            if (enableDebug) Debug.Log("[Teleporter] Quest belum sesuai, teleporter terkunci.");
        }
    }

    //private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    if (enableDebug) Debug.Log("[Teleporter] Scene loaded → LoadGame()");
    //    if (enableDebug) Debug.Log($"[Teleporter] Mencoba load scene: {nextScene}. Scene count in build: {SceneManager.sceneCountInBuildSettings}");

    //    SaveController.Instance.LoadGame();

    //    // NEW: pindahkan player ke spawn point yang sesuai
    //    if (!string.IsNullOrEmpty(SaveController.Instance.nextSpawnPoint))
    //    {
    //        SpawnPoint[] spawnPoints = FindObjectsOfType<SpawnPoint>();
    //        foreach (var sp in spawnPoints)
    //        {
    //            if (sp.spawnPointID == SaveController.Instance.nextSpawnPoint)
    //            {
    //                GameObject player = GameObject.FindGameObjectWithTag("Player");
    //                if (player != null)
    //                {
    //                    player.transform.position = sp.transform.position;

    //                    if (enableDebug) Debug.Log($"[Teleporter] Player dipindahkan ke spawn point {sp.spawnPointID} pada posisi {sp.transform.position}");
    //                }
    //                // reset nextSpawnPoint biar tidak dipakai lagi
    //                SaveController.Instance.nextSpawnPoint = null;
    //                break;
    //            }
    //        }
    //    }


    //    SceneManager.sceneLoaded -= OnSceneLoaded;
    //}

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StartCoroutine(DelayedLoad());
    }

    private IEnumerator DelayedLoad()
    {
        yield return null; // tunggu satu frame
        SaveController.Instance.LoadGame();

        // Pindahkan player ke spawn point
        if (!string.IsNullOrEmpty(SaveController.Instance.nextSpawnPoint))
        {
            SpawnPoint[] spawnPoints = FindObjectsOfType<SpawnPoint>();
            foreach (var sp in spawnPoints)
            {
                if (sp.spawnPointID == SaveController.Instance.nextSpawnPoint)
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null)
                        player.transform.position = sp.transform.position;
                    SaveController.Instance.nextSpawnPoint = null;
                    break;
                }
            }
        }
    }

    private bool CheckQuestCondition()
    {
        if (questRequirement == QuestRequirementType.None)
        {
            if (enableDebug) Debug.Log("[Teleporter] Tidak ada requirement, bebas teleport.");
            return true;
        }

        if (string.IsNullOrEmpty(requiredQuest))
        {
            Debug.LogWarning("[Teleporter] requiredQuest kosong, mengizinkan teleport.");
            return true;
        }

        switch (questRequirement)
        {
            case QuestRequirementType.Active:
                bool active = QuestController.Instance.IsQuestActive(requiredQuest);
                if (enableDebug) Debug.Log($"[Teleporter] Cek Active quest {requiredQuest} → {active}");
                return active;

            case QuestRequirementType.Completed:
                bool completed = QuestController.Instance.IsQuestCompleted(requiredQuest)
                                 || QuestController.Instance.IsQuestHandedIn(requiredQuest);
                if (enableDebug) Debug.Log($"[Teleporter] Cek Completed quest {requiredQuest} → {completed}");
                return completed;

            default:
                return false;
        }
    }
}
