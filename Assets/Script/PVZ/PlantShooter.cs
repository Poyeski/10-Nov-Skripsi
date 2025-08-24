using UnityEngine;

public class PlantShooter : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform shootPoint;
    public float cooldown = 1f;       // Sama seperti BasicShooter
    private float cooldownTimer;

    [Header("Detection Settings")]
    public float range = 5f;
    public LayerMask shootMask;

    private GameObject target;

    [Header("Audio Settings")]
    public AudioClip[] shootClips;
    private AudioSource source;

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        cooldownTimer = 0f;
    }

    private void Update()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan semua logika saat pause

        cooldownTimer -= Time.deltaTime;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, range, shootMask);
        Debug.DrawRay(transform.position, transform.right * range, Color.green);

        if (hit.collider)
        {
            target = hit.collider.gameObject;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan tembak saat pause
        if (cooldownTimer > 0) return;

        cooldownTimer = cooldown; // reset timer

        // Play audio
        if (shootClips.Length > 0)
            source.PlayOneShot(shootClips[Random.Range(0, shootClips.Length)]);

        // Instantiate bullet
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
        BulletPVZ b = bullet.GetComponent<BulletPVZ>();
        if (b != null)
        {
            b.isZombieBullet = false; // Plant bullet
            b.SetDirection(Vector2.right, false);
        }
    }

}
