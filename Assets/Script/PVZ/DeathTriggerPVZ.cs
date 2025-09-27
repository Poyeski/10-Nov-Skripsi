using UnityEngine;

public class DeathTriggerPVZ : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie") && other.gameObject.layer == LayerMask.NameToLayer("Target"))
        {
            Debug.Log("[DeathTriggerPVZ] Zombie mencapai garis akhir → Game Over!");

            if (GameOverController.Instance != null)
                GameOverController.Instance.TriggerGameOver();
        }
    }
}
