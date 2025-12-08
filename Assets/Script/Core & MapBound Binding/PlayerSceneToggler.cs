using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class PlayerSceneToggler : MonoBehaviour
{
    [Header("Explicit References (assign via Inspector)")]
    [SerializeField] private GameObject player;            // Root Player
    [SerializeField] private PlayerAimWeapon playerAim;    // Komponen tembak di Player
    [SerializeField] private GameObject uiRoot;            // Root UI global (menu/pause HUD)
    [SerializeField] private GameObject aimRoot;           // UI aim milik Player
    [SerializeField] private GameObject healthBarRoot;     // UI HP milik Player

    [Header("Debug")]
    [SerializeField] private bool logVerbose = false;

    private MenuController menuController; // cache komponen di uiRoot

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        AssertRefs();

        if (uiRoot != null)
            menuController = uiRoot.GetComponent<MenuController>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void Start()
    {
        ApplyFor(SceneManager.GetActiveScene());
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyFor(SceneManager.GetActiveScene());
    }

    private void OnActiveSceneChanged(Scene oldScene, Scene newScene)
    {
        ApplyFor(newScene);
    }

    private void ApplyFor(Scene scene)
    {
        if (!AssertRefs()) return;

        // Ambil SceneSettings milik scene aktif
        var settings = FindObjectsOfType<SceneSettings>(true)
                       .FirstOrDefault(s => s.gameObject.scene == scene);

        if (settings == null)
        {
            Debug.LogWarning($"[PlayerSceneToggler] No SceneSettings found in scene '{scene.name}'. " +
                             "Each scene must contain exactly one SceneSettings.");
            return;
        }

        // 1) Player root ON/OFF
        SetActiveIfChanged(player, settings.enablePlayer, $"Player in '{scene.name}'");

        // 2) UI global → bukan lagi SetActive, tapi toggle komponen MenuController
        if (menuController != null && menuController.enabled != settings.enableUI)
        {
            menuController.enabled = settings.enableUI;
            if (logVerbose) Debug.Log($"[PlayerSceneToggler] UI in '{scene.name}' → MenuController.enabled = {settings.enableUI}");
        }

        // 3) Combat ON/OFF
        if (playerAim != null && playerAim.enabled != settings.enableCombat)
        {
            playerAim.enabled = settings.enableCombat;
            if (logVerbose) Debug.Log($"[PlayerSceneToggler] Combat in '{scene.name}' → PlayerAimWeapon.enabled = {settings.enableCombat}");
        }

        SetActiveIfChanged(aimRoot, settings.enableCombat, $"Aim UI in '{scene.name}'");
        SetActiveIfChanged(healthBarRoot, settings.enableCombat, $"HealthBar UI in '{scene.name}'");

        // 🔹 Tambahkan ini supaya Player teleport ke spawn point setiap scene load
        MovePlayerToSpawn(scene);
    }

    private bool AssertRefs()
    {
        bool ok = true;
        if (player == null) { Debug.LogError("[PlayerSceneToggler] 'player' is not assigned."); ok = false; }
        if (playerAim == null) { Debug.LogError("[PlayerSceneToggler] 'playerAim' is not assigned."); ok = false; }
        if (uiRoot == null) { Debug.LogError("[PlayerSceneToggler] 'uiRoot' is not assigned."); ok = false; }
        if (aimRoot == null) { Debug.LogError("[PlayerSceneToggler] 'aimRoot' is not assigned."); ok = false; }
        if (healthBarRoot == null) { Debug.LogError("[PlayerSceneToggler] 'healthBarRoot' is not assigned."); ok = false; }
        return ok;
    }

    private void SetActiveIfChanged(GameObject go, bool shouldEnable, string label)
    {
        if (go.activeSelf != shouldEnable)
        {
            go.SetActive(shouldEnable);
            if (logVerbose) Debug.Log($"[PlayerSceneToggler] {label} → setActive({shouldEnable})");
        }
        else if (logVerbose)
        {
            Debug.Log($"[PlayerSceneToggler] {label} → no change (already {go.activeSelf})");
        }
    }

    private void MovePlayerToSpawn(Scene scene)
    {
        if (player == null) return;

        // Cari SpawnPoint di scene (asumsi punya script SpawnPoint)
        var spawnPoints = FindObjectsOfType<SpawnPoint>();
        if (spawnPoints.Length == 0) return;

        // Default: spawn pertama di scene
        SpawnPoint spawn = spawnPoints[0];

        // 🔹 Jika SaveController punya nextSpawnPoint, gunakan itu
        if (SaveController.Instance != null && !string.IsNullOrEmpty(SaveController.Instance.nextSpawnPoint))
        {
            spawn = spawnPoints.FirstOrDefault(sp => sp.spawnPointID == SaveController.Instance.nextSpawnPoint) ?? spawn;
            SaveController.Instance.nextSpawnPoint = null; // reset
        }

        player.transform.position = spawn.transform.position;

        if (logVerbose)
            Debug.Log($"[PlayerSceneToggler] Player dipindahkan ke SpawnPoint '{spawn.spawnPointID}' di scene '{scene.name}'");
    }

}

