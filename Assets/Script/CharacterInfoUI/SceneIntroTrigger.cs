using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneIntroTrigger : MonoBehaviour
{
    [Header("Intro Data untuk Scene Ini")]
    public CharacterIntroData introData;

    [Tooltip("Apakah intro ini hanya muncul sekali saja (per sesi permainan)?")]
    public bool showOnce = true;

    private static HashSet<string> shownScenes = new HashSet<string>();

    private void Start()
    {
        // Cek apakah intro sudah pernah ditampilkan (jika showOnce diaktifkan)
        string sceneName = SceneManager.GetActiveScene().name;

        if (showOnce && shownScenes.Contains(sceneName))
            return;

        if (introData != null && CharacterIntroUI.Instance != null)
        {
            CharacterIntroUI.Instance.ShowIntro(introData);
            shownScenes.Add(sceneName);
        }
    }
}
