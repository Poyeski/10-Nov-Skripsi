using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MapDetailController : MonoBehaviour
{
    [Header("UI References")]
    public Image sceneMapImageUI;
    public GameObject mapNotAvailableText; // Teks "Map tidak tersedia"

    [Header("Scene Maps")]
    public List<SceneMapData> sceneMaps; // Diisi lewat Inspector

    private void OnEnable()
    {
        UpdateMapImage();
    }

    public void UpdateMapImage()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        SceneMapData mapData = sceneMaps.Find(m => m.sceneName == currentScene);

        if (mapData != null && mapData.showMap && mapData.sceneMapImage != null)
        {
            sceneMapImageUI.sprite = mapData.sceneMapImage;
            sceneMapImageUI.enabled = true;
            mapNotAvailableText?.SetActive(false);
        }
        else
        {
            sceneMapImageUI.sprite = null;
            sceneMapImageUI.enabled = false;
            mapNotAvailableText?.SetActive(true);
        }
    }
}
