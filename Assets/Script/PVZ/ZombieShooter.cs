using UnityEngine;

public class ZombieShooter : MonoBehaviour
{
    [Header("Zombie Data")]
    public ZombieType type;        // data zombie (ScriptableObject)
    public Transform firePoint;    // posisi spawn bullet

    [Header("Shooting Settings")]
    public LayerMask shootMask;    // biasanya "Plant"
    public float range = 5f;       // jangkauan tembak (bisa override type.shootRange)
    private float cooldownTimer;

    [Header("Audio Settings")]
    public AudioClip[] shootClips;
    private AudioSource source;

    private GameObject target;

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        cooldownTimer = 0f;
        if (type != null)
            range = type.shootRange;
    }

    private void Update()
    {
        if (PauseController.IsGamePaused) return; // Hentikan logika shoot saat pause
        if (type == null || !type.canShoot) return;

        cooldownTimer -= Time.deltaTime;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.left, range, shootMask);
        Debug.DrawRay(transform.position, Vector2.left * range, Color.red);

        if (hit.collider != null)
        {
            target = hit.collider.gameObject;
            Shoot();
        }
    }


    private void Shoot()
    {
        if (PauseController.IsGamePaused) return; // <<< Tambahan: hentikan tembak saat pause
        if (cooldownTimer > 0) return;

        cooldownTimer = type.shootCooldown; // reset cooldown sesuai data zombie

        // Play shoot audio
        if (shootClips.Length > 0)
            source.PlayOneShot(shootClips[Random.Range(0, shootClips.Length)]);

        // Spawn bullet
        GameObject bullet = Instantiate(type.bulletPrefab, firePoint.position, Quaternion.identity);
        BulletPVZ b = bullet.GetComponent<BulletPVZ>();
        if (b != null)
        {
            b.damage = type.shootDamage;
            b.SetDirection(Vector2.left, true); // arah zombie tetap kiri
        }
    }

}


