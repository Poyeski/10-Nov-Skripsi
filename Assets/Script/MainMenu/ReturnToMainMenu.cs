using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "Main Menu"; // pastikan sama dengan nama scene di Build Settings

    [Header("Optional")]
    [Tooltip("Jika true, akan unload scene Core atau gameplay tambahan sebelum kembali ke menu.")]
    [SerializeField] private bool unloadAdditiveScenes = true;

    public void GoToMainMenu()
    {
        // Jika ingin unload scene lain terlebih dahulu
        if (unloadAdditiveScenes)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.name != mainMenuSceneName)
                    SceneManager.UnloadSceneAsync(scene);
            }
        }

        // Load scene Main Menu
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
        Debug.Log("[ReturnToMainMenu] Loading Main Menu...");
    }
}
