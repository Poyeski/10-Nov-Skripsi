using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharacterIntroUI : MonoBehaviour
{
    public static CharacterIntroUI Instance;

    [Header("UI References")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        // Singleton + DontDestroyOnLoad
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Pastikan tombol close terhubung
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners(); // aman dari listener ganda
            closeButton.onClick.AddListener(HideIntro);
        }

        // Pastikan panel awal tersembunyi
        if (introPanel != null)
            introPanel.SetActive(false);
    }

    /// <summary>
    /// Tampilkan panel intro karakter
    /// </summary>
    public void ShowIntro(CharacterIntroData data)
    {
        if (data == null || introPanel == null) return;

        titleText.text = data.title;
        characterImage.sprite = data.realLifeImage;
        descriptionText.text = data.description;

        introPanel.SetActive(true);

        // Pause game
        PauseController.SetPause(true);
    }

    /// <summary>
    /// Sembunyikan panel intro dan lanjutkan game
    /// </summary>
    public void HideIntro()
    {
        if (introPanel != null)
            introPanel.SetActive(false);

        // Resume game
        PauseController.SetPause(false);
    }
}
