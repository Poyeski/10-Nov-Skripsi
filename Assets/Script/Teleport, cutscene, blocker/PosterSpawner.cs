using UnityEngine;

public class PosterSpawner : MonoBehaviour
{
    [Header("Poster Settings")]
    public GameObject posterPrefab;       // Prefab poster
    public int posterCount = 10;          // Jumlah poster yang ingin di-spawn
    public Vector2 spawnRangeX = new Vector2(-5f, 5f); // Range horizontal spawn
    public float spawnHeightOffset = 2f;  // Offset vertikal dari pesawat
    public float posterLifeTime = 10f;    // Berapa lama poster ada di scene sebelum dihancurkan

    [Header("Physics Settings")]
    public float minTorque = -50f;        // Random torque minimum
    public float maxTorque = 50f;         // Random torque maksimum
    public float minScale = 0.8f;         // Skala random minimum
    public float maxScale = 1.2f;         // Skala random maksimum

    // Fungsi dipanggil saat pesawat lewat
    public void SpawnPosters()
    {
        for (int i = 0; i < posterCount; i++)
        {
            // Posisi acak relatif ke pesawat
            Vector3 spawnPos = transform.position + new Vector3(
                Random.Range(spawnRangeX.x, spawnRangeX.y),
                spawnHeightOffset,
                0f
            );

            // Buat instance poster
            GameObject posterInstance = Instantiate(posterPrefab, spawnPos, Quaternion.identity);

            // Random skala
            float scale = Random.Range(minScale, maxScale);
            posterInstance.transform.localScale = new Vector3(scale, scale, 1f);

            // Rigidbody2D harus ada di prefab
            Rigidbody2D rb = posterInstance.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.gravityScale = 1f; // Pastikan gravitasi ON
                rb.AddTorque(Random.Range(minTorque, maxTorque)); // Tambahkan putaran acak
            }

            // Auto destroy poster setelah beberapa detik
            Destroy(posterInstance, posterLifeTime);
        }
    }
}
