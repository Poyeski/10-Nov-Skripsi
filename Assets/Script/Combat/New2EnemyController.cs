using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class New2EnemyController : MonoBehaviour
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

    [Header("Range Settings")]
    public float detectionRange = 8f;
    public float attackRange = 5f;

    [Header("Animator")]
    public Animator animator;

    [Header("Player Target")]
    private Transform player;

    [Header("Boundaries")]
    [SerializeField] private GameObject mapBound;
    private BoxCollider2D currentArea;

    [Header("Obstacle Detection")]
    public LayerMask obstacleLayer;

    [Header("Weapon Settings")]
    public int bulletsPerBurst = 1;
    public float burstCooldown = 1f;
    public float spreadAngle = 0f;
    public bool mustStopToShoot = false;
    public bool preferCloseRange = false;
    public bool preferMidRange = false;
    public bool preferLongRange = false;
    public bool reduceDamageByDistance = false;

    private Rigidbody2D rb;
    private float fireCooldown;
    private Vector2 lastMoveDir;

    public enum WeaponType { Sniper, SMG, LMG, BoltAction, AssaultRifle }
    public WeaponType weaponType;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (gunTransform == null)
            gunTransform = transform.Find("Gun");

        if (gunEndPoint == null)
            gunEndPoint = transform.Find("Gun/GunEndPointPosition");

        if (animator == null)
            animator = GetComponent<Animator>();

        fireCooldown = 0f;

        if (mapBound != null)
        {
            foreach (BoxCollider2D area in mapBound.GetComponentsInChildren<BoxCollider2D>())
            {
                if (area.OverlapPoint(transform.position))
                {
                    currentArea = area;
                    if (showDebug)
                        Debug.Log("Enemy spawn di area: " + area.gameObject.name);
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (player == null || health <= 0) return;

        float distanceToPlayer = Vector2.Distance(player.position, transform.position);

        if (distanceToPlayer > detectionRange)
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        Vector2 nextPos = (Vector2)transform.position + direction * moveSpeed * Time.deltaTime;

        // Movement behavior based on range preference
        if (preferCloseRange && distanceToPlayer > attackRange * 0.6f)
        {
            TryMoveTo(direction, nextPos);
        }
        else if (preferMidRange && (distanceToPlayer < attackRange * 0.5f || distanceToPlayer > attackRange * 1.2f))
        {
            Vector2 preferredDir = distanceToPlayer < attackRange ? -direction : direction;
            TryMoveTo(preferredDir, (Vector2)transform.position + preferredDir * moveSpeed * Time.deltaTime);
        }
        else if (preferLongRange && distanceToPlayer < attackRange * 0.8f)
        {
            TryMoveTo(-direction, (Vector2)transform.position - direction * moveSpeed * Time.deltaTime);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }

        // Gun Rotation
        if (gunTransform != null)
        {
            Vector2 aimDir = (player.position - gunTransform.position).normalized;
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            gunTransform.rotation = Quaternion.Euler(0, 0, angle);

            SpriteRenderer gunSprite = gunTransform.GetComponent<SpriteRenderer>();
            if (gunSprite != null)
                gunSprite.flipY = (angle > 90 || angle < -90);
        }

        if (distanceToPlayer <= attackRange)
        {
            fireCooldown -= Time.deltaTime;
            if (fireCooldown <= 0f)
            {
                if (!mustStopToShoot || (mustStopToShoot && animator.GetBool("IsWalking") == false))
                {
                    StartCoroutine(BurstFire());
                    fireCooldown = burstCooldown;
                }
            }
        }
    }

    IEnumerator BurstFire()
    {
        for (int i = 0; i < bulletsPerBurst; i++)
        {
            ShootAtPlayer();
            yield return new WaitForSeconds(1f / fireRate);
        }
    }

    void TryMoveTo(Vector2 dir, Vector2 nextPos)
    {
        if (!CanMoveToPosition(nextPos) || !IsInsideMapBound(nextPos))
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        rb.MovePosition(nextPos);
        animator.SetBool("IsWalking", true);
        animator.SetFloat("InputX", dir.x);
        animator.SetFloat("InputY", dir.y);
        lastMoveDir = dir;
        animator.SetFloat("LastInputX", lastMoveDir.x);
        animator.SetFloat("LastInputY", lastMoveDir.y);
    }

    bool CanMoveToPosition(Vector2 targetPos)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, targetPos - (Vector2)transform.position, 0.5f, obstacleLayer);
        if (hit.collider != null)
        {
            if (showDebug) Debug.Log("Enemy blocked by: " + hit.collider.name);
            return false;
        }
        return true;
    }

    void ShootAtPlayer()
    {
        if (bulletPrefab == null || gunEndPoint == null) return;

        Vector2 shootDir = (player.position - gunEndPoint.position).normalized;
        float angle = Mathf.Atan2(shootDir.y, shootDir.x) * Mathf.Rad2Deg;
        float spread = Random.Range(-spreadAngle, spreadAngle);
        Quaternion bulletRotation = Quaternion.Euler(0f, 0f, angle + spread);

        GameObject bullet = Instantiate(bulletPrefab, gunEndPoint.position, bulletRotation);
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        if (rbBullet != null)
            rbBullet.linearVelocity = bullet.transform.right * 10f;

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.isEnemyBullet = true;

            float baseDamage = GetWeaponDamage();
            if (reduceDamageByDistance)
            {
                float distance = Vector2.Distance(player.position, transform.position);
                baseDamage *= Mathf.Clamp01(1f - (distance / attackRange));
            }

            bulletScript.damage = baseDamage;
        }

        Destroy(bullet, 3f);
    }

    float GetWeaponDamage()
    {
        switch (weaponType)
        {
            case WeaponType.Sniper: return 40f;
            case WeaponType.SMG: return 6f;
            case WeaponType.LMG: return 8f;
            case WeaponType.BoltAction: return 15f;
            case WeaponType.AssaultRifle: return 10f;
            default: return 10f;
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (healthBarFill != null)
            healthBarFill.fillAmount = health / 50f;

        StartCoroutine(FlashRed());

        if (health <= 0)
            Destroy(gameObject);
    }

    IEnumerator FlashRed()
    {
        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
        }
    }

    bool IsInsideMapBound(Vector2 pos)
    {
        if (currentArea == null) return true;
        return currentArea.OverlapPoint(pos);
    }

    void OnDrawGizmosSelected()
    {
#if UNITY_EDITOR
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
#endif
    }
}
