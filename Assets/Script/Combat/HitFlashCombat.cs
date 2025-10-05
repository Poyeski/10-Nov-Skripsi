using UnityEngine;
using System.Collections;

public class HitFlashCombat : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] spriteRenderers;
    [SerializeField] private Color flashColorValue = Color.red;   // ganti nama
    [SerializeField] private float flashDurationValue = 0.1f;     // ganti nama

    private Color[] originalColors;

    private void Awake()
    {
        originalColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(DoFlash());
    }

    private IEnumerator DoFlash()
    {
        foreach (var sr in spriteRenderers)
            sr.color = flashColorValue;   // pakai nama baru

        yield return new WaitForSeconds(flashDurationValue); // pakai nama baru

        for (int i = 0; i < spriteRenderers.Length; i++)
            spriteRenderers[i].color = originalColors[i];
    }
}
