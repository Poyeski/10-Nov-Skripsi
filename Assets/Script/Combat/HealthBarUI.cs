using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Slider healthBarSlider;

    // Method untuk memperbarui UI health bar
    public void UpdateHealthBarUI(int currentHealth, int maxHealth)
    {
        healthBarSlider.value = (float)currentHealth / maxHealth; // Update health bar berdasarkan persentase
    }
}
