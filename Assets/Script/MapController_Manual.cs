using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class MapController_Manual : MonoBehaviour
{
    public static MapController_Manual Instance { get; set; } // Singleton instance of MapController_Manual


    public GameObject mapParent; // Parent GameObject for the map
    List<Image> mapImages; // List to hold map images

    public Color highlightColour = Color.yellow; // Color to highlight the map image
    public Color dimmedColour = new Color(1f, 1f, 1f, 0.5f); // Color to dim the map image

    public RectTransform playerIconTransform;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Ensure only one instance exists
            
        }
        else
        {
            Instance = this; // Set the singleton instance
        }

        mapImages = mapParent.GetComponentsInChildren<Image>().ToList(); // Get all Image components in the mapParent and convert to a list

    }

    public void HighlighArea(string areaName)
    {
        foreach (Image area in mapImages)
        {
            area.color = dimmedColour; // Dim all areas

        }

        Image currentArea = mapImages.Find(x => x.name == areaName); // Find the area with the specified name
    
        if(currentArea != null)
        {
            currentArea.color = highlightColour; // Highlight the found area
        
            playerIconTransform.position = currentArea.GetComponent<RectTransform>().position; // Move the player icon to the position of the highlighted area
        }
        else
        {
            Debug.LogWarning("Area not found: " + areaName); // Log a warning if the area is not found
        }
    }

    

}
