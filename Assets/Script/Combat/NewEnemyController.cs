using UnityEngine;
using UnityEngine.UI;

public class NewEnemyController : MonoBehaviour
{
    [Header("General Settings")]
    public float moveSpeed = 2f;
    public float health = 50f;
    public Transform gunTransform;
    public Transform gunEndPoint;
    public Image healthBarFill;
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    public bool showDebug = false;

    [Header("Animator")]
    public Animator animator;

    [Header("Player Target")]
    private Transform player;

    [Header("Boundaries")]
    [SerializeField] private GameObject mapBound; // Parent of T1, F1 (BoxCollider2D trigger)

    private Rigidbody2D rb;
    private float fireCooldown;
    private Vector2 lastMoveDir;

    public enum WeaponType { Rifle, SMG, Shotgun }
    public WeaponType weaponType;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (gunTransform == null)
            gunTransform = transform.Find("Gun");

        if (gunEndPoint == null)
            gunEndPoint = transform.Find("Gun/GunEndPointPosition");

        if (animator == null)
            animator = GetComponent<Animator>();

        fireCooldown = 0f;
    }

    void Update()
    {
        if (player == null || health <= 0) return;

        Vector2 direction = (player.position - transform.position).normalized;

        // Cek apakah gerakan akan menabrak tembok (Obstacle Layer)
        Vector2 nextPos = (Vector2)transform.position + direction * moveSpeed * Time.deltaTime;
        if (!CanMoveToPosition(nextPos))
            return;

        // Cek batas Map
        if (!IsInsideMapBound(nextPos))
            return;

        // Movement
        rb.MovePosition(nextPos);

        // Animator
        animator.SetBool("IsWalking", true);
        animator.SetFloat("InputX", direction.x);
        animator.SetFloat("InputY", direction.y);
        lastMoveDir = direction;
        animator.SetFloat("LastInputX", lastMoveDir.x);
        animator.SetFloat("LastInputY", lastMoveDir.y);

        // Rotasi senjata
        if (gunTransform != null)
        {
            Vector2 aimDir = (player.position - gunTransform.position).normalized;
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            gunTransform.rotation = Quaternion.Euler(0, 0, angle);

            SpriteRenderer gunSprite = gunTransform.GetComponent<SpriteRenderer>();
            if (gunSprite != null)
                gunSprite.flipY = (angle > 90 || angle < -90);
        }

        // Shooting
        fireCooldown -= Time.deltaTime;
        if (fireCooldown <= 0f)
        {
            ShootAtPlayer();
            fireCooldown = 1f / fireRate;
        }
    }

    bool CanMoveToPosition(Vector2 targetPos)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, targetPos - (Vector2)transform.position, 0.5f, LayerMask.GetMask("Obstacle"));

        if (hit.collider != null)
        {
            if (showDebug)
                Debug.Log("Enemy blocked by: " + hit.collider.name);
            return false;
        }
        return true;
    }


    void ShootAtPlayer()
    {
        if (bulletPrefab == null || gunEndPoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, gunEndPoint.position, Quaternion.identity);
        Vector2 shootDir = (player.position - gunEndPoint.position).normalized;

        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        if (rbBullet != null)
        {
            rbBullet.linearVelocity = shootDir * 10f;
        }

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.isEnemyBullet = true;
            bulletScript.damage = GetWeaponDamage();
        }

        Destroy(bullet, 3f);
    }

    float GetWeaponDamage()
    {
        switch (weaponType)
        {
            case WeaponType.Rifle: return 10f;
            case WeaponType.SMG: return 5f;
            case WeaponType.Shotgun: return 20f;
            default: return 10f;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (healthBarFill != null)
            healthBarFill.fillAmount = health / 50f;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    bool IsInsideMapBound(Vector2 pos)
    {
        if (mapBound == null) return true;

        foreach (BoxCollider2D area in mapBound.GetComponentsInChildren<BoxCollider2D>())
        {
            if (area.OverlapPoint(pos))
                return true;
        }
        return false;
    }
}
