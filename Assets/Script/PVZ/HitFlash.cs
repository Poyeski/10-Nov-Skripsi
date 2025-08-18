using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    public Color flashColor = Color.white;  // Bisa diubah di Inspector
    public float flashDuration = 0.1f;      // Lama waktu flash

    private SpriteRenderer sr;
    private Color originalColor;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            originalColor = sr.color;
        }
    }

    public void Flash()
    {
        if (sr == null) return;

        sr.color = flashColor;  // Gunakan warna dari inspector
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), flashDuration);
    }

    private void ResetColor()
    {
        if (sr != null)
        {
            sr.color = originalColor;
        }
    }
}
