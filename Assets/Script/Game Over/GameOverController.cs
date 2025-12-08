using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public static GameOverController Instance { get; private set; }

    [Header("UI Death Screen (drag dari Core/UI)")]
    [SerializeField] private GameObject deathUI; // GameObject "Death" dari Core

    [Header("Settings")]
    [Tooltip("Nama scene di mana Game Over dinonaktifkan (misal ending/cutscene).")]
    public string[] excludedScenes; // 🔧 Revisi: daftar scene tanpa GameOver

    private bool hasGameOver = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (deathUI != null)
            deathUI.SetActive(false);

        SceneManager.sceneLoaded += OnSceneLoaded; // 🔧 Revisi: cek scene saat load
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetStateForScene(scene);
    }

    private bool IsExcludedScene(string sceneName)
    {
        foreach (var s in excludedScenes)
        {
            if (s == sceneName) return true;
        }
        return false;
    }

    public void TriggerGameOver()
    {
        // 🔧 Revisi: skip jika di excludedScenes
        if (IsExcludedScene(SceneManager.GetActiveScene().name)) return;

        if (hasGameOver) return;

        hasGameOver = true;
        PauseController.SetPause(true);

        if (deathUI != null)
        {
            deathUI.SetActive(true);

            // 🔹 Dapatkan Animator dan trigger animasi Death
            Animator anim = deathUI.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("DeathAnim"); // pastikan parameter di Animator sama
            }
        }

        Debug.Log("[GameOverController] Game Over dipicu!");
    }

    public void OnMainMenu()
    {
        PauseController.SetPause(false);
        hasGameOver = false;
        if (deathUI != null) deathUI.SetActive(false);

        SceneManager.LoadScene("Main Menu");
    }

    public void OnRestartLevel()
    {
        PauseController.SetPause(false);
        hasGameOver = false;
        if (deathUI != null) deathUI.SetActive(false);

        // ✅ Ambil nama scene aktif saat ini
        string currentScene = SceneManager.GetActiveScene().name;

        // 🧩 Jika SaveController ada dan punya data, pakai itu
        if (SaveController.Instance != null && !string.IsNullOrEmpty(SaveController.Instance.CurrentSceneName))
        {
            Debug.Log("[GameOverController] Restart level → " + SaveController.Instance.CurrentSceneName);
            SaveController.Instance.PrepareTeleport(SaveController.Instance.CurrentSceneName);
        }
        else
        {
            // ✅ Fallback: reload scene aktif langsung
            Debug.LogWarning("[GameOverController] SaveController tidak ditemukan atau belum menyimpan — reload scene aktif.");
            SceneManager.LoadScene(currentScene);
        }

        // set nextSpawnPoint kosong → pakai spawn default scene
        if (SaveController.Instance != null)
        {
            SaveController.Instance.nextSpawnPoint = "";
            SaveController.Instance.PrepareTeleport(SaveController.Instance.CurrentSceneName);
        }
    }


    public void ResetStateForScene(Scene scene)
    {
        hasGameOver = false;
        if (deathUI != null) deathUI.SetActive(false);
    }
}
