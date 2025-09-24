using UnityEngine;

public class QuestLocationTrigger : MonoBehaviour
{
    [SerializeField] private string locationID = "DefaultLocationID";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"[QuestLocationTrigger] Player masuk lokasi {locationID}");
            QuestEvents.OnLocationReached?.Invoke(locationID); // ✅ trigger event
        }
    }
}
