using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickupUIController : MonoBehaviour
{

    public static ItemPickupUIController Instance { get; private set; } // Singleton instance of the ItemPickupUIController

    public GameObject popupPrefab;// The prefab for the item pickup popup UI
    public int maxPopups = 5; // Maximum number of popups to display at once
    public float popupDuration = 3f; // Duration for which each popup will be displayed

    private readonly Queue<GameObject> activePopups = new(); // Queue to manage active popups


    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    }

    public void ShowItemPickup(string itemName, Sprite itemIcon)
    {
        GameObject newPopup = Instantiate(popupPrefab, transform); // Instantiate a new popup from the prefab
        newPopup.GetComponentInChildren<TMP_Text>().text = itemName; // Set the item name in the popup text

        Image itemImage = newPopup.transform.Find("ItemIcon")?.GetComponent<Image>(); // Find the item icon image in the popup
        if (itemImage != null)
        {
            itemImage.sprite = itemIcon; // Set the item icon sprite in the popup
        }

        activePopups.Enqueue(newPopup); // Add the new popup to the queue
        if(activePopups.Count > maxPopups) // Check if the number of active popups exceeds the maximum
        {
            Destroy(activePopups.Dequeue()); // Remove the oldest popup
        }

        //fade out and destroy
        StartCoroutine(FadeOutAndDestroy(newPopup)); // Start the coroutine to fade out and destroy the popup

    }

    // This method is called when the item pickup popup is instantiated

    //private IEnumerator FadeOutAndDestroy(GameObject popup)
    //{
    //    yield return new WaitForSeconds(popupDuration); // Wait for the specified duration

    //    if (popup != null) yield break; // Check if the popup is null before proceeding

    //    CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>(); // Get the CanvasGroup component for fading

    //    // Start fading out the popup
    //    for (float timePassed = 0; timePassed < 1f; timePassed += Time.deltaTime)
    //    {
    //        if (popup != null) yield break;// Check if the popup is null before proceeding
    //        canvasGroup.alpha = 1f - timePassed; // Decrease the alpha value for fading out
    //        yield return null; // Wait for the next frame
    //    }

    //    Destroy(popup); // Destroy the popup after fading out
    //}

    private IEnumerator FadeOutAndDestroy(GameObject popup)
    {
        yield return new WaitForSeconds(popupDuration); // Tunggu durasi popup

        if (popup == null) yield break; // Kalau popup sudah dihancurkan entah oleh sistem, berhenti

        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>(); // Ambil CanvasGroup
        if (canvasGroup == null)
        {
            canvasGroup = popup.AddComponent<CanvasGroup>(); // Tambahkan jika belum ada
        }

        // Fade out perlahan
        float duration = 1f;
        float timePassed = 0f;
        while (timePassed < duration)
        {
            if (popup == null) yield break;
            timePassed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, timePassed / duration); // alpha dari 1 ke 0
            yield return null;
        }

        Destroy(popup); // Hancurkan setelah fade out
    }

}




