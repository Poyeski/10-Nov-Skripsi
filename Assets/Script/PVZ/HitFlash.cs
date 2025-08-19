using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Debug")]
    [SerializeField] private bool debugLog = true;

    private SpriteRenderer mainSprite;
    private SpriteRenderer overlay;
    private Coroutine flashRoutine;

    private void Awake()
    {
        mainSprite = GetComponent<SpriteRenderer>();

        // bikin overlay object
        GameObject overlayObj = new GameObject("FlashOverlay");
        overlayObj.transform.SetParent(transform);
        overlayObj.transform.localPosition = Vector3.zero;

        overlay = overlayObj.AddComponent<SpriteRenderer>();
        overlay.sprite = mainSprite.sprite;
        overlay.sortingLayerID = mainSprite.sortingLayerID;
        overlay.sortingOrder = mainSprite.sortingOrder + 10; // pastikan di atas
        overlay.color = new Color(0, 0, 0, 0); // invisible awal
    }

    public void TriggerFlash(bool debugLog = false)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(debugLog));
    }

    private IEnumerator FlashRoutine(bool debugLog)
    {
        // update overlay sprite supaya match sprite terbaru (misal deathSprite)
        overlay.sprite = mainSprite.sprite;

        overlay.color = flashColor;
        if (debugLog) Debug.Log($"[HitFlash] Flash ON ({flashColor}) di {gameObject.name}");

        yield return new WaitForSeconds(flashDuration);

        overlay.color = new Color(0, 0, 0, 0);
        if (debugLog) Debug.Log($"[HitFlash] Flash OFF di {gameObject.name}");
    }

}

