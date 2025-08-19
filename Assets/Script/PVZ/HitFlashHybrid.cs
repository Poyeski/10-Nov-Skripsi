using UnityEngine;
using System.Collections;

public class HitFlashHybrid : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color originalColor;

    [Header("Flash Settings")]
    public Color flashColor = Color.red;
    public float flashDuration = 0.1f;
    public bool enableDebugLog = true;

    private Zombie zombie;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        zombie = GetComponent<Zombie>();
        if (sr != null) originalColor = sr.color;
    }

    public void Flash()
    {
        if (zombie != null && zombie.IsFrozen)
        {
            if (enableDebugLog)
                Debug.Log("[HitFlashHybrid] Skip flash karena zombie sedang frozen");
            return;
        }

        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        if (sr == null) yield break;

        if (enableDebugLog)
            Debug.Log("[HitFlashHybrid] Mulai flash");

        sr.color = flashColor;
        yield return new WaitForSeconds(flashDuration);

        sr.color = originalColor;

        if (enableDebugLog)
            Debug.Log("[HitFlashHybrid] Flash selesai, kembali ke warna asli");
    }
}
