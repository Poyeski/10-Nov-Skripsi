using UnityEngine;
using UnityEngine.Playables;

public class MallabyCutsceneTrigger : MonoBehaviour
{
    [SerializeField] private PlayableDirector mallabyTimeline;
    private bool hasPlayed = false;

    private void OnTriggerEnter2D(Collider2D collision) // 🔹 Ganti ke trigger
    {
        if (hasPlayed) return;

        // Pastikan hanya bullet yang bisa trigger
        if (collision.CompareTag("Bullet")) // 🔹 pastikan prefab Bullet pakai tag "Bullet"
        {
            hasPlayed = true;

            if (mallabyTimeline != null)
            {
                mallabyTimeline.Play();
            }
            else
            {
                Debug.LogWarning("Mallaby Timeline belum di-assign!");
            }

            // Optional: disable collider supaya nggak kena bullet lagi
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
