using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System.Collections;

public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button btnNewGame;
    [SerializeField] private Button btnLoadGame;
    [SerializeField] private Button btnSettings;
    [SerializeField] private Button btnExit;

    [Header("UI Panels")]
    [SerializeField] private GameObject settingsUI; // 👈 drag SettingsUI di Inspector

    [Header("Scene Names")]
    [SerializeField] private string coreSceneName = "Core";       // nama scene Core
    [SerializeField] private string firstLevelScene;  // scene gameplay pertama

    [Header("Spawn (Optional)")]
    [SerializeField] private string firstSpawnId; // harus sama dg SpawnPoint.id di firstLevelScene (boleh kosong)

    [Header("Credit UI")]
    [SerializeField] private GameObject creditUI; // drag panel CreditUI ke sini di Inspector

    [SerializeField] private Button btnCredit; // tombol Credit di Main Menu
    [SerializeField] private Button btnCreditBack; // tombol Back di dalam CreditUI

    [Header("🔹 Input Nama (Integrasi dengan PlayerNameInput)")]
    [SerializeField] private PlayerNameInput playerNameInput; // drag PlayerNameInput (GameObject) ke sini di Inspector


    private string SavePath => Path.Combine(Application.persistentDataPath, "saveData.json");

    private void Awake()
    {
        // Optional: matikan tombol Load jika belum ada save
        if (btnLoadGame) btnLoadGame.interactable = File.Exists(SavePath);

        // sambungkan tombol ke fungsi (kalau belum di Inspector)
        if (btnSettings) btnSettings.onClick.AddListener(OnSettings);
    }

    private void Start()
    {
        // Hubungkan tombol credit & back
        if (btnCredit) btnCredit.onClick.AddListener(OnCredit);
        if (btnCreditBack) btnCreditBack.onClick.AddListener(CloseCredit);
    }


    // === SETTINGS ===
    public void OnSettings()
    {
        if (settingsUI != null)
        {
            settingsUI.SetActive(true); // aktifkan panel
            Debug.Log("[MainMenuUI] Settings UI dibuka.");
        }
    }

    public void CloseSettings()
    {
        if (settingsUI != null)
        {
            settingsUI.SetActive(false); // sembunyikan panel
            Debug.Log("[MainMenuUI] Settings UI ditutup.");
        }
    }

    // === NEW GAME ===
    public void OnNewGame()
    {
        Debug.Log("[MainMenuUI] Tombol New Game ditekan.");

        // Stop musik menu dulu
        if (AudioManager_MainMenu.Instance != null)
            AudioManager_MainMenu.Instance.StopAllMusic();
        // Sebelum Load scene firstLevelScene
        // pastikan hapus player atau enemy yang DDOL lama
        CleanupPersistentObjects();
        StartCoroutine(NewGameRoutine());

        // 🔹 Jika ada sistem input nama, munculkan panel dulu
        if (playerNameInput != null)
        {
            playerNameInput.ShowNamePanelAndThenStartGame(StartNewGameSequence);
        }
        else
        {
            // Kalau tidak ada sistem nama, langsung mulai game
            StartCoroutine(NewGameRoutine());
        }
    }

    // 🔹 Fungsi ini dipanggil setelah pemain isi nama dan klik "Mulai!"
    private void StartNewGameSequence()
    {
        StartCoroutine(NewGameRoutine());
    }

    private IEnumerator NewGameRoutine()
    {
        // 1) hapus save lama (mulai fresh)
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("[MainMenu] Old save deleted.");
        }

        // 2) pastikan Core sudah terload (ADDlTIVE), sekali saja
        if (!IsSceneLoaded(coreSceneName))
        {
            var op = SceneManager.LoadSceneAsync(coreSceneName, LoadSceneMode.Additive);
            yield return op;
            yield return null; // beri 1 frame agar DDOL dari Core siap
        }

        // 3) siapkan spawn (opsional)
        //TravelContext.TargetSpawnId = firstSpawnId;
        //TravelContext.UseSpawnOverride = !string.IsNullOrEmpty(firstSpawnId);

        // 4) pindah ke level pertama (SINGLE → mengganti Main Menu)
        var load = SceneManager.LoadSceneAsync(firstLevelScene, LoadSceneMode.Single);
        yield return load;
    }

    // === LOAD GAME ===
    public void OnLoadGame()
    {
        // Stop musik menu dulu
        if (AudioManager_MainMenu.Instance != null)
            AudioManager_MainMenu.Instance.StopAllMusic();

        StartCoroutine(LoadGameRoutine());
    }

    private IEnumerator LoadGameRoutine()
    {
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("[MainMenu] No save file found.");
            yield break;
        }

        // 1) pastikan Core loaded (Additive)
        if (!IsSceneLoaded(coreSceneName))
        {
            var op = SceneManager.LoadSceneAsync(coreSceneName, LoadSceneMode.Additive);
            yield return op;
            yield return null;
        }

        // 2) baca header save → tentukan scene tujuan
        string json = File.ReadAllText(SavePath);
        SaveHeader header = JsonUtility.FromJson<SaveHeader>(json);

        // Tidak pakai spawn override saat load (biar posisi dari save dipakai)
        //TravelContext.TargetSpawnId = null;
        //TravelContext.UseSpawnOverride = false;

        // 3) load scene tersimpan (prefer buildIndex)
        bool loaded = false;
        if (header.sceneBuildIndex >= 0 && header.sceneBuildIndex < SceneManager.sceneCountInBuildSettings)
        {
            yield return SceneManager.LoadSceneAsync(header.sceneBuildIndex, LoadSceneMode.Single);
            loaded = true;
        }
        else if (!string.IsNullOrEmpty(header.sceneName))
        {
            yield return SceneManager.LoadSceneAsync(header.sceneName, LoadSceneMode.Single);
            loaded = true;
        }

        if (!loaded)
        {
            Debug.LogWarning("[MainMenu] Saved scene not found. Loading first level as fallback.");
            yield return SceneManager.LoadSceneAsync(firstLevelScene, LoadSceneMode.Single);
        }
    }

    public void OnCredit()
    {
        if (creditUI != null)
        {
            creditUI.SetActive(true);
            Debug.Log("[MainMenuUI] Credit UI dibuka.");
        }
    }

    public void CloseCredit()
    {
        if (creditUI != null)
        {
            creditUI.SetActive(false);
            Debug.Log("[MainMenuUI] Credit UI ditutup.");
        }
    }

    public void OnExit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private bool IsSceneLoaded(string name)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).name == name) return true;
        return false;
    }

    private void CleanupPersistentObjects()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) Destroy(player);

        var allies = GameObject.FindGameObjectsWithTag("Ally");
        foreach (var a in allies) Destroy(a);

        var enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var e in enemies) Destroy(e);

        // opsional: destroy VIP juga
        var vip = GameObject.FindGameObjectsWithTag("VIP");
        foreach (var e in vip) Destroy(e);

        var boss = GameObject.FindGameObjectsWithTag("Boss");
        foreach (var e in boss) Destroy(e);
    }

    [System.Serializable]
    private class SaveHeader
    {
        public string sceneName;
        public int sceneBuildIndex = -1;
    }
}
