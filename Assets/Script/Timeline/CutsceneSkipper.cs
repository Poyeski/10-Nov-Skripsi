using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class CutsceneSkipper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayableDirector director;
    [SerializeField] private Button skipButton;

    [Header("Optional Settings")]
    [SerializeField] private bool autoHideAfterSkip = true;

    private bool hasSkipped = false;

    void Start()
    {
        if (skipButton != null)
            skipButton.onClick.AddListener(SkipCutscene);
    }

    private void Update()
    {
        // Contoh: otomatis sembunyikan tombol jika timeline selesai
        if (director != null && director.state != PlayState.Playing && skipButton.gameObject.activeSelf)
        {
            skipButton.gameObject.SetActive(false);
        }
    }

    public void SkipCutscene()
    {
        if (director == null || hasSkipped) return;

        // Lompat ke akhir timeline
        director.time = director.duration;
        director.Evaluate(); // Update state ke posisi akhir

        // (Opsional) Jalankan event Signal terakhir secara manual
        director.Stop();

        if (autoHideAfterSkip && skipButton != null)
            skipButton.gameObject.SetActive(false);

        hasSkipped = true;
    }
}
