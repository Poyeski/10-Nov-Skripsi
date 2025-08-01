using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapController_Dynamic : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform mapParent; // Reference to the parent RectTransform of the map UI
    public GameObject mapPrefab; // Prefab for the map UI element
    public RectTransform playerIcon; // Reference to the player's icon RectTransform

    [Header("Colours")]
    public Color defaultColour = Color.gray; // Default color for the map UI elements
    public Color currentAreaColor = Color.green; // Color for the current area on the map

    [Header("Map Settings")]
    public GameObject MapBounds; // Reference to the map bounds GameObject
    public BoxCollider2D initialArea; // Reference to the initial area BoxCollider2D
    public float mapScale = 10f; // Scale factor for the map UI elements

    private BoxCollider2D[] mapAreas; // Array to hold all map area BoxCollider2D components
    private Dictionary<string, RectTransform> uiAreas = new Dictionary<string, RectTransform>(); // Dictionary to map area names to their UI RectTransforms

    public static MapController_Dynamic Instance { get; set; } // Singleton instance of MapController_Dynamic

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // Set the singleton instance
        }
        else
        {
            Destroy(gameObject); // Ensure only one instance exists
        }

        mapAreas = MapBounds.GetComponentsInChildren<BoxCollider2D>(); // Get all BoxCollider2D components in the map bounds
    }

    //GenerateMap
    public void GenerateMap(BoxCollider2D newCurrentArea = null)
    {
        BoxCollider2D currentArea = newCurrentArea != null ? newCurrentArea : initialArea; // Use the provided area or the initial area if none is provided

        //ClearMap
        ClearMap();

        foreach (BoxCollider2D area in mapAreas)
        {
            //CreateAreaUI
            CreateAreaUI(area, area == currentArea); // Create UI for each area, highlighting the current area
        }

        //move player icon
        MovePlayerIcon(currentArea.name); // Move the player icon to the current area position

        // Pastikan ikon pemain berada di atas semua area map (layer paling atas)
        playerIcon.SetAsLastSibling();
    }

    //ClearMap
    //private void ClearMap()
    //{
    //    foreach (Transform child in mapParent)
    //    {
    //        Destroy(child.gameObject); // Destroy all child UI elements in the map parent
    //    }

    //    uiAreas.Clear(); // Clear the dictionary mapping area names to UI RectTransforms
    //}
    private void ClearMap()
    {
        foreach (Transform child in mapParent)
        {
            if (child.name != "PlayerIcon") // <-- jangan hapus PlayerIcon
            {
                Destroy(child.gameObject);
            }
        }

        uiAreas.Clear();
    }


    //CreateAreaUI
    private void CreateAreaUI(BoxCollider2D area, bool isCurrent)
    {
        //Instantiate profab for Image
        GameObject areaImage = Instantiate(mapPrefab, mapParent); // Instantiate the map prefab as a child of the map parent
        RectTransform rectTransform = areaImage.GetComponent<RectTransform>(); // Get the RectTransform component of the instantiated prefab

        //Get Bounds
        Bounds bounds = area.bounds; // Get the bounds of the area BoxCollider2D

        //Scale UI Image to fit map and Bounds
        rectTransform.sizeDelta = new Vector2(bounds.size.x * mapScale, bounds.size.y * mapScale); // Set the size of the RectTransform based on the area bounds and map scale
        rectTransform.anchoredPosition = bounds.center * mapScale; // Set the anchored position of the RectTransform based on the area bounds center and map scale

        //Set Color based on current or not
        areaImage.GetComponent<Image>().color = isCurrent ? currentAreaColor : defaultColour; // Set the color of the Image component based on whether it is the current area or not

        //add to dictionary
        uiAreas[area.name] = rectTransform; // Add the area name and its corresponding RectTransform to the dictionary

    }


    //UpdateCurrentArea
    public void UpdateCurrentArea(string newCurrentArea)
    {
        //update colour
        foreach (KeyValuePair<string, RectTransform> area in uiAreas)
        {
            area.Value.GetComponent<Image>().color = area.Key == newCurrentArea ? currentAreaColor : defaultColour; // Update the color of the area UI element based on whether it is the current area or not
        }

        //MovePlayerIcon
        MovePlayerIcon(newCurrentArea); // Move the player icon to the new current area position

    }

    private void MovePlayerIcon(string newCurrentArea)
    {
        if (uiAreas.TryGetValue(newCurrentArea, out RectTransform areaUI))
        {
            // Jangan update posisi jika sudah sama (hindari reset posisi scroll)
            if ((playerIcon.anchoredPosition - areaUI.anchoredPosition).sqrMagnitude > 0.1f)
            {
                playerIcon.anchoredPosition = areaUI.anchoredPosition;
                Debug.Log($"MovePlayerIcon: Setting icon pos to {areaUI.anchoredPosition}");
            }
        }
    }

}