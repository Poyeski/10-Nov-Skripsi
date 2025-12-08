using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class PlayerNameInput : MonoBehaviour
{
    [Header("UI Input Nama")]
    public GameObject namePanel;               // Panel utama (Image besar)
    public TMP_InputField nameInputField;      // Input nama
    public string defaultPlayerName = "Pemain"; // Nama default kalau kosong

    [Header("UI Main Menu")]
    public GameObject mainMenuRoot;            // Root panel Main Menu (semua tombol utama)
    public TMP_Text playerNameDisplay;         // 🔹 Teks untuk menampilkan nama pemain ("Selamat datang, Alif!")

    [Header("Debug / Opsi Tambahan")]
    public bool logVerbose = true;             // Log untuk debugging

    private bool hasNameSaved = false;
    private string currentPlayerName = "";

    private void Start()
    {
        // Cek apakah sudah ada nama tersimpan
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            hasNameSaved = true;
            currentPlayerName = PlayerPrefs.GetString("PlayerName");

            // 🔹 Panel input disembunyikan, menu utama aktif
            if (namePanel != null) namePanel.SetActive(false);
            if (mainMenuRoot != null) mainMenuRoot.SetActive(true);

            // 🔹 Tampilkan nama pemain di teks
            UpdatePlayerNameDisplay();

            if (logVerbose)
                Debug.Log($"[PlayerNameInput] Nama tersimpan: {currentPlayerName}");
        }
        else
        {
            // 🔹 Pertama kali main → tampilkan panel input, nonaktifkan menu
            hasNameSaved = false;
            if (namePanel != null) namePanel.SetActive(true);
            if (mainMenuRoot != null) mainMenuRoot.SetActive(false);

            // Fokuskan ke input field
            if (nameInputField != null)
                EventSystem.current.SetSelectedGameObject(nameInputField.gameObject);

            if (logVerbose)
                Debug.Log("[PlayerNameInput] Panel input nama ditampilkan (pertama kali main).");
        }
    }

    public void OnConfirmName()
    {
        string playerName = nameInputField.text.Trim();

        // Jika kosong, pakai default
        if (string.IsNullOrEmpty(playerName))
        {
            playerName = defaultPlayerName;
            if (logVerbose)
                Debug.LogWarning("[PlayerNameInput] Nama kosong, pakai default: " + playerName);
        }

        // 🔹 Simpan nama ke PlayerPrefs
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();

        currentPlayerName = playerName;
        hasNameSaved = true;

        // 🔹 Tutup panel input, aktifkan menu utama
        if (namePanel != null)
            namePanel.SetActive(false);
        if (mainMenuRoot != null)
            mainMenuRoot.SetActive(true);

        // 🔹 Update teks nama di menu utama
        UpdatePlayerNameDisplay();

        if (logVerbose)
            Debug.Log($"[PlayerNameInput] Nama disimpan: {playerName}. Panel ditutup, menu aktif.");
    }

    public void ResetName()
    {
        PlayerPrefs.DeleteKey("PlayerName");
        hasNameSaved = false;
        currentPlayerName = "";

        if (mainMenuRoot != null)
            mainMenuRoot.SetActive(false);
        if (namePanel != null)
            namePanel.SetActive(true);
        if (nameInputField != null)
            nameInputField.text = "";

        if (playerNameDisplay != null)
            playerNameDisplay.text = "";

        if (logVerbose)
            Debug.Log("[PlayerNameInput] Nama dihapus, panel input dibuka lagi.");
    }

    // 🔹 Menampilkan nama di UI Main Menu
    private void UpdatePlayerNameDisplay()
    {
        if (playerNameDisplay != null)
        {
            playerNameDisplay.text = $"{currentPlayerName}!";
        }
    }

    // 🔹 Fungsi untuk menampilkan panel nama, lalu lanjutkan ke callback
    public void ShowNamePanelAndThenStartGame(System.Action onFinishInput)
    {
        // Aktifkan panel nama, nonaktifkan main menu
        if (namePanel != null) namePanel.SetActive(true);
        if (mainMenuRoot != null) mainMenuRoot.SetActive(false);

        // Set callback ke tombol "Mulai!"
        var confirmButton = namePanel.GetComponentInChildren<UnityEngine.UI.Button>();
        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(() =>
            {
                OnConfirmName(); // simpan nama
                onFinishInput?.Invoke(); // lanjut ke New Game
            });
        }

        if (logVerbose)
            Debug.Log("[PlayerNameInput] Panel nama ditampilkan sebelum memulai game baru.");
    }

}
