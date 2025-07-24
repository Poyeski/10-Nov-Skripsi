using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImages; // Array of tab images to be controlled
    public GameObject pages; // Reference to the pages GameObject


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActivateTab(0); // Activate the first tab by default
    }

    public void ActivateTab(int tabNo)
    {
        for (int i = 0; i < pages.transform.childCount; i++) // Use childCount to iterate over child objects
        {
            GameObject page = pages.transform.GetChild(i).gameObject; // Access each child GameObject
            page.SetActive(false);
            tabImages[i].color = Color.gray; // Change the color of inactive tab images to gray
        }
        pages.transform.GetChild(tabNo).gameObject.SetActive(true); // Activate the selected tab page
        tabImages[tabNo].color = Color.white; // Change the color of the active tab image to white
    }
}