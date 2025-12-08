using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    private string saveLocation;// Location where the save data will be stored
    private InventoryController inventoryController; // Reference to the InventoryController script
    //private HotbarController hotbarController; // Reference to the HotbarController script
    private Chest[] chests; // Array to hold all chests in the scene

    public static SaveController Instance { get; private set; }
    private SaveData currentData = new SaveData();

    public string nextSpawnPoint; // temporary storage


    [SerializeField] private bool enableDebug = true;

    [SerializeField] private string currentSceneName; // 🔧 simpan nama scene terakhir
    public string CurrentSceneName   // 🔧 properti publik untuk GameOverController
    {
        get => currentSceneName;
        set => currentSceneName = value;
    }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Awal load -> simpan scene aktif
       
        currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        // 🆕 Tambah listener untuk update scene otomatis
        SceneManager.sceneLoaded += OnSceneChanged; // <-- tambahkan baris ini
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitialiseComponents(); // Initialize components and set up save location
        StartCoroutine(DelayedLoad());
        PrintSaveLocation(); // Debug.Log the save file location
        SceneManager.sceneLoaded += OnSceneLoaded_Teleport;// kata dika taruh di start, tapi gk tahu posisinya di sini atau di atas intialise component
    }

    public void PrepareTeleport(string sceneName)
    {

        //SceneManager.sceneLoaded += OnSceneLoaded_Teleport; //kata dika coba taruh di start
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoaded_Teleport(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded_Teleport; //breakpoint
        StartCoroutine(DelayedLoadTeleport());
    }

    private IEnumerator DelayedLoadTeleport()
    {
        yield return null; //breakpoint
        InitialiseComponents() ;
        LoadGame();

        if (!string.IsNullOrEmpty(nextSpawnPoint))
        {
            SpawnPoint[] spawnPoints = FindObjectsOfType<SpawnPoint>();
            foreach (var sp in spawnPoints)
            {
                if (sp.spawnPointID == nextSpawnPoint)
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null)
                        player.transform.position = sp.transform.position;
                    nextSpawnPoint = null;
                    break;
                }
            }
        }
    }


    private IEnumerator DelayedLoad()
    {
        yield return null; // tunggu 1 frame
        LoadGame();// Load the game state when the script starts
    }

    // This method initializes the components and sets the save location
    private void InitialiseComponents()
    {
        //define the save location
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindObjectOfType<InventoryController>(); // Find the InventoryController in the scene
        //hotbarController = FindObjectOfType<HotbarController>(); // Find the HotbarController in the scene
        chests = FindObjectsOfType<Chest>(); // Find all chests in the scene

    }

    public void SaveGame()
    {
        CinemachineConfiner2D confiner = FindFirstObjectByType<CinemachineConfiner2D>();// Find the first CinemachineConfiner2D in the scene
        // 🟢 NEW - Null safety
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            if (enableDebug) Debug.LogError("[SaveController] Player tidak ditemukan saat SaveGame!");
            return;
        }
        if (inventoryController == null) inventoryController = FindObjectOfType<InventoryController>();
        //if (hotbarController == null) hotbarController = FindObjectOfType<HotbarController>();
        if (QuestController.Instance == null)
        {
            if (enableDebug) Debug.LogError("[SaveController] QuestController.Instance masih null!");
            return;
        }

        if (confiner != null && confiner.BoundingShape2D != null)
        {
            //SaveData saveData = new SaveData
            currentData = new SaveData
            {
                playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
                mapBoundary = confiner.BoundingShape2D.name,
                inventorySaveData = inventoryController.GetInventoryItems(),
                //hotbarSaveData = hotbarController.GetHotbarItems(),
                chestSaveData = GetChestsState(), // Get the state of all chests in the scene
                questProgressData = QuestController.Instance.activateQuests,
                cancelledQuestData = QuestController.Instance.cancelledQuests, // ⬅ tambahan ini
                handinQuestIDs = QuestController.Instance.handinQuestIDs, // Get the list of quest IDs that can be handed in

                //tambahan dari fauzan
                sceneName = SceneManager.GetActiveScene().name,
                sceneBuildIndex = SceneManager.GetActiveScene().buildIndex,


                knownNPCNames = CharacterUIController.Instance.GetKnownNPCNames(), // <-- ini ditambahkan

                enemyStates = FindObjectsOfType<New2EnemyController>().Select(b => new EnemySaveData
                {
                    enemyID = b.enemyID,
                    isDead = b.health <= 0, // pakai health dari New2EnemyController
                    position = b.transform.position
                }).ToList(),

                bossStates = FindObjectsOfType<BossController>().Select(b => new BossSaveData
                 {
                     bossID = b.bossID,
                     isDead = b.IsDead, // asumsi kamu punya flag ini di BossController
                     position = b.transform.position
                 }).ToList(),

                 allyStates = FindObjectsOfType<AllyController>().Select(a => new AllySaveData
                 {
                     allyID = a.allyID,
                     isDead = a.IsDead,
                     position = a.transform.position
                 }).ToList(),
            };

            // restore musuh
            New2EnemyController[] enemies = FindObjectsOfType<New2EnemyController>();
            foreach (var enemy in enemies)
            {
                var enemyData = currentData.enemyStates.Find(e => e.enemyID == enemy.enemyID);
                if (enemyData != null)
                {
                    enemy.gameObject.SetActive(!enemyData.isDead); //comment: nonaktifkan jika mati
                    enemy.transform.position = enemyData.position; //comment: apply posisi terakhir
                }
                else
                {
                    enemy.gameObject.SetActive(true); //comment: default aktif jika tidak ada di save
                }
            }

            // 🔹 REVISI: restore musuh sudah ada di bawah, sekarang tambah restore boss
            BossController[] bosses = FindObjectsOfType<BossController>();
            foreach (var boss in bosses)
            {
                var bossData = currentData.bossStates.FirstOrDefault(b => b.bossID == boss.bossID);
                if (bossData != null)
                {
                    boss.gameObject.SetActive(!bossData.isDead);
                    boss.transform.position = bossData.position;
                }
                else
                {
                    boss.gameObject.SetActive(true);
                }
            }

            // 🔹 Restore Ally
            AllyController[] allies = FindObjectsOfType<AllyController>();
            foreach (var ally in allies)
            {
                var allyData = currentData.allyStates.FirstOrDefault(a => a.allyID == ally.allyID);
                if (allyData != null)
                {
                    ally.gameObject.SetActive(!allyData.isDead);
                    ally.transform.position = allyData.position;
                }
                else
                {
                    ally.gameObject.SetActive(true);
                }
            }



            Debug.Log($"[SaveGame] Inventory items saved: {InventoryController.Instance.GetInventoryItems().Count}");
            foreach (var data in InventoryController.Instance.GetInventoryItems())
            {
                Debug.Log($"[SaveGame] Item ID={data.itemID}, Qty={data.quantity}, Slot={data.slotIndex}");
            }
            //File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData, true)); // Serialize the save data to JSON and write it to the file
            File.WriteAllText(saveLocation, JsonUtility.ToJson(currentData, true));
            if (enableDebug) Debug.Log("[SaveController] Game saved ke " + saveLocation);   

        }

    }
    // Get the state of all chests in the scene
    private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>(); // Create a list to hold the states of all chests

        foreach (Chest chest in chests) // Loop through each chest in the scene
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.ChestID, // Get the unique identifier for the chest
                isOpened = chest.IsOpened // Check if the chest has been opened
            };
            chestStates.Add(chestSaveData); // Add the chest state to the list
        }

        return chestStates;// Return the list of chest states
    }

    // Load the saved game state from the file
    public void LoadGame()
    {
        if (File.Exists(saveLocation)) // Check if the save file exists
        {

            string json = File.ReadAllText(saveLocation); // Read the JSON data from the file
            //SaveData saveData = JsonUtility.FromJson<SaveData>(json); // Deserialize the JSON data into a SaveData object
            currentData = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
            //Debug.Log($"[LoadGame] Loaded {saveData.inventorySaveData.Count} items...");

            Debug.Log($"[LoadGame] Loaded {currentData.inventorySaveData.Count} items...");


            //foreach (var data in saveData.inventorySaveData)
            foreach (var data in currentData.inventorySaveData)
            {
                Debug.Log($"[LoadGame] Slot={data.slotIndex}, ItemID={data.itemID}, Qty={data.quantity}");
            }
            GameObject player = GameObject.FindGameObjectWithTag("Player"); // Find the player GameObject

            if (player != null)
            {
                // ❌ jangan selalu pakai posisi saveData
                if (string.IsNullOrEmpty(nextSpawnPoint))
                {
                    // kalau tidak teleport, pakai posisi terakhir dari save
                    //player.transform.position = saveData.playerPosition;
                    player.transform.position = currentData.playerPosition;
                    //if (enableDebug) Debug.Log("[SaveController] Player diposisikan ke saveData " + saveData.playerPosition);
                    if (enableDebug) Debug.Log("[SaveController] Player diposisikan ke saveData " + currentData.playerPosition);
                }
                else
                {
                    if (enableDebug) Debug.Log("[SaveController] Teleport aktif, player akan diposisikan via SpawnPoint.");
                }
            }
            CinemachineConfiner2D confiner = FindFirstObjectByType<CinemachineConfiner2D>(); // Find the first CinemachineConfiner2D in the scene

            if (confiner != null)
            {
                //GameObject boundaryObject = GameObject.Find(saveData.mapBoundary);
                GameObject boundaryObject = GameObject.Find(currentData.mapBoundary);

                // Check if the boundary object exists
                //BoxCollider2D savedMapBoundary = GameObject.Find(saveData.mapBoundary)?.GetComponent<BoxCollider2D>(); // Find the saved map boundary by name and get its BoxCollider2D component
                BoxCollider2D savedMapBoundary = GameObject.Find(currentData.mapBoundary)?.GetComponent<BoxCollider2D>(); // Find the saved map boundary by name and get its BoxCollider2D component
                MapController_Dynamic.Instance?.GenerateMap(savedMapBoundary); // Generate the map based on the current area

                if (boundaryObject != null)
                {
                    Collider2D newBoundary = boundaryObject.GetComponent<Collider2D>();
                    if (newBoundary != null)
                    {
                        confiner.BoundingShape2D = newBoundary;
                    }
                    else
                    {
                        //Debug.LogWarning("Collider2D not found on boundary object: " + saveData.mapBoundary);
                        Debug.LogWarning("Collider2D not found on boundary object: " + currentData.mapBoundary);
                    }
                }
                else
                {
                    //Debug.LogWarning("Boundary object not found: " + saveData.mapBoundary);
                    Debug.LogWarning("Boundary object not found: " + currentData.mapBoundary);
                }
            }

            //MapController_Manual.Instance?.HighlighArea(saveData.mapBoundary); // Highlight the area on the map based on the saved map boundary name
            MapController_Manual.Instance?.HighlighArea(currentData.mapBoundary); // Highlight the area on the map based on the saved map boundary name

            //Debug.Log($"[LoadGame] Jumlah item di saveData = {saveData.inventorySaveData.Count}");
            Debug.Log($"[LoadGame] Jumlah item di saveData = {currentData.inventorySaveData.Count}");

            //inventoryController.SetInventoryItems(saveData.inventorySaveData); // Set the inventory items from the saved data
            inventoryController.SetInventoryItems(currentData.inventorySaveData);
            //hotbarController.SetHotbarItems(saveData.hotbarSaveData); // Set the hotbar items from the saved data

            //Load chests state
            //LoadChestStates(saveData.chestSaveData); // Load the states of all chests from the saved data
            LoadChestStates(currentData.chestSaveData); // Load the states of all chests from the saved data

            //QuestController.Instance.LoadQuestProgress(saveData.questProgressData); // Load the quest progress from the saved data
            //QuestController.Instance.cancelledQuests = saveData.cancelledQuestData ?? new List<QuestProgress>();
            //QuestController.Instance.handinQuestIDs = saveData.handinQuestIDs; // Set the list of quest IDs that can be handed in

            QuestController.Instance.LoadQuestProgress(currentData.questProgressData); // Load the quest progress from the saved data
            QuestController.Instance.cancelledQuests = currentData.cancelledQuestData ?? new List<QuestProgress>();
            QuestController.Instance.handinQuestIDs = currentData.handinQuestIDs; // Set the list of quest IDs that can be handed in

            //  add pengecekan null biar aman
            //StartCoroutine(RestoreCharacterList(saveData.knownNPCNames));
            //StartCoroutine(RestoreCharacterList(saveData.knownNPCNames ?? new List<string>()));
            StartCoroutine(RestoreCharacterList(currentData.knownNPCNames ?? new List<string>()));

            // 🔹 REVISI: disable enemy yang sudah mati berdasarkan enemyID
            // restore musuh
            New2EnemyController[] enemies = FindObjectsOfType<New2EnemyController>();
            foreach (var enemy in enemies)
            {
                var enemyData = currentData.enemyStates.Find(e => e.enemyID == enemy.enemyID);
                if (enemyData != null)
                {
                    enemy.gameObject.SetActive(!enemyData.isDead); //comment: nonaktifkan jika mati
                    enemy.transform.position = enemyData.position; //comment: apply posisi terakhir
                }
                else
                {
                    enemy.gameObject.SetActive(true); //comment: default aktif jika tidak ada di save
                }
            }

            // 🔹 REVISI: restore boss
            BossController[] bosses = FindObjectsOfType<BossController>();
            foreach (var boss in bosses)
            {
                var bossData = currentData.bossStates.FirstOrDefault(b => b.bossID == boss.bossID);
                if (bossData != null)
                {
                    boss.gameObject.SetActive(!bossData.isDead);
                    boss.transform.position = bossData.position;
                }
                else
                {
                    boss.gameObject.SetActive(true);
                }
            }

            // 🔹 Restore Ally
            AllyController[] allies = FindObjectsOfType<AllyController>();
            foreach (var ally in allies)
            {
                var allyData = currentData.allyStates.FirstOrDefault(a => a.allyID == ally.allyID);
                if (allyData != null)
                {
                    ally.gameObject.SetActive(!allyData.isDead);
                    ally.transform.position = allyData.position;
                }
                else
                {
                    ally.gameObject.SetActive(true);
                }
            }

        }
        else
        {
            SaveGame(); // If the save file does not exist, create a new save

            inventoryController.SetInventoryItems(new List<InventorySaveData>()); // Set the inventory items from the saved data
            //hotbarController.SetHotbarItems(new List<InventorySaveData>()); // Set the hotbar items from the saved data

            MapController_Dynamic.Instance?.GenerateMap();

            // Tambahan opsional untuk keamanan
            CharacterUIController.Instance?.ClearNPCList();
        }

    }

    // Load the states of all chests from the saved data
    private void LoadChestStates(List<ChestSaveData> chestStates)
    { 
        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.ChestID); // Find the chest state by its ID
        
            if(chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened); // Set the chest's opened state based on the saved data
            }
        }
    }

    public void PrintSaveLocation()
    {
        Debug.Log("Save file location: " + saveLocation);
    }

    private IEnumerator RestoreCharacterList(List<string> npcNames)
    {
        // Tunggu satu frame agar NPC-NPC di scene sudah aktif
        yield return new WaitForEndOfFrame();

        // Refresh NPCDatabase agar mendaftarkan ulang semua NPC yang aktif di scene
        NPCDatabase.Instance.Refresh();

        if (npcNames == null) yield break;

        foreach (string npcName in npcNames)
        {
            Debug.Log($"[SaveController] Trying to restore: {npcName}");
            NPCDialogue data = NPCDatabase.Instance.GetDialogueByName(npcName);
            if (data != null)
            {
                CharacterUIController.Instance.ShowNPC(data.npcName, data.npcPortrait, data);
                Debug.Log($"[SaveController] Restored NPC: {npcName}");
            }
            else
            {
                Debug.LogWarning($"NPC '{npcName}' tidak ditemukan di NPCDatabase saat restore!");
            }
        }
    }

    public EnemySaveData GetEnemyState(string enemyID)
    {
        // 🔹 REVISI: ini sudah benar, memastikan cari berdasarkan ID statis
        return currentData.enemyStates.FirstOrDefault(e => e.enemyID == enemyID);
    }

    public void RegisterEnemyDeath(string enemyID)
    {
        // 🔹 REVISI: jika musuh mati, langsung update save
        var existing = currentData.enemyStates.FirstOrDefault(e => e.enemyID == enemyID);
        if (existing == null)
            currentData.enemyStates.Add(new EnemySaveData { enemyID = enemyID, isDead = true });
        else
            existing.isDead = true;

        SaveGame(); // langsung save biar aman
    }

    public BossSaveData GetBossState(string bossID) // 🔹 REVISI
    {
        return currentData.bossStates.FirstOrDefault(b => b.bossID == bossID);
    }

    public void RegisterBossDeath(string bossID) // 🔹 REVISI
    {
        var existing = currentData.bossStates.FirstOrDefault(b => b.bossID == bossID);
        if (existing == null)
        {
            currentData.bossStates.Add(new BossSaveData { bossID = bossID, isDead = true });
        }
        else
        {
            existing.isDead = true;
        }

        SaveGame(); // langsung save biar aman
    }

    public AllySaveData GetAllyState(string allyID)
    {
        return currentData.allyStates.FirstOrDefault(a => a.allyID == allyID);
    }

    public void RegisterAllyDeath(string allyID)
    {
        var existing = currentData.allyStates.FirstOrDefault(a => a.allyID == allyID);
        if (existing == null)
        {
            currentData.allyStates.Add(new AllySaveData { allyID = allyID, isDead = true });
        }
        else
        {
            existing.isDead = true;
        }

        SaveGame();
    }

    // 🆕 Tambahan baru
    private void OnSceneChanged(Scene scene, LoadSceneMode mode)
    {
        // Abaikan scene yang merupakan Core atau Main Menu
        if (scene.name == "Main Menu" || scene.name.Contains("Core")) return;

        // Update scene gameplay terakhir
        currentSceneName = scene.name;

        if (enableDebug)
            Debug.Log($"[SaveController] Scene gameplay aktif diperbarui → {currentSceneName}");
    }

    // 🆕 Tambahan baru
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneChanged; // lepas listener biar nggak dobel
    }

}
