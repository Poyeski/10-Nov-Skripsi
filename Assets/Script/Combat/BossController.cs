using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq;

public class BossController : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] public string bossID;
    private bool isDead = false;
    public bool IsDead => isDead || health <= 0;

    [Header("General Settings")]
    public float moveSpeed = 2f;
    public float health = 200f; // Boss lebih tebal
    public Transform gunTransform;
    public Transform gunEndPoint;
    public Image healthBarFill;
    public GameObject bulletPrefab;
    public float fireRate = 1f;
    public bool showDebug = false;

    [Header("Range Settings")]
    public float detectionRange = 10f;
    public float attackRange = 6f;

    [Header("Animator")]
    public Animator animator;

    public enum TargetPriority { PlayerFirst, AllyFirst, VIPFirst, Balance }
    [Header("Target Settings")]
    public TargetPriority targetPriority = TargetPriority.PlayerFirst;
    private Transform currentTarget;

    [Header("Hit Effect")]
    [SerializeField] private HitFlashCombat hitFlash; // tambahkan ini

    [Header("Boundaries")]
    public GameObject mapBound;
    private BoxCollider2D currentArea;

    [Header("Obstacle Detection")]
    public LayerMask obstacleLayer;

    [Header("Weapon Settings")]
    public int bulletsPerBurst = 2;
    public float burstCooldown = 1.5f;
    public float spreadAngle = 2f;
    public bool mustStopToShoot = false;
    public bool preferCloseRange = false;
    public bool preferMidRange = false;
    public bool preferLongRange = false;
    public bool reduceDamageByDistance = false;

    private Rigidbody2D rb;
    private float fireCooldown;
    private Vector2 lastMoveDir;
    private SpriteRenderer spriteRenderer;

    public enum WeaponType { Sniper, SMG, LMG, BoltAction, AssaultRifle }
    public WeaponType weaponType;

    void Awake()
    {
        if (string.IsNullOrEmpty(bossID))
            bossID = $"{gameObject.scene.name}_{gameObject.name}_{System.Guid.NewGuid()}";
    }

    void Start()
    {
        var bossData = SaveController.Instance?.GetBossState(bossID);
        if (bossData != null && bossData.isDead)
        {
            gameObject.SetActive(false);
        }

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gunTransform ??= transform.Find("Gun");
        gunEndPoint ??= transform.Find("Gun/GunEndPointPosition");
        animator ??= GetComponent<Animator>();

        fireCooldown = 0f;

        if (mapBound != null)
        {
            foreach (BoxCollider2D area in mapBound.GetComponentsInChildren<BoxCollider2D>())
            {
                if (area.OverlapPoint(transform.position))
                {
                    currentArea = area;
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        if (isDead || health <= 0) return;

        FindTarget();

        if (currentTarget == null)
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        float distanceToTarget = Vector2.Distance(currentTarget.position, transform.position);
        Vector2 direction = (currentTarget.position - transform.position).normalized;

        HandlePreferredRangeMovement(distanceToTarget, direction);

        RotateGun();

        float effectiveAttackRange = attackRange * 1.25f;
        if (distanceToTarget <= effectiveAttackRange)
        {
            if (IsLineOfSightClear(currentTarget))
            {
                fireCooldown -= Time.deltaTime;
                if (fireCooldown <= 0f)
                {
                    if (!mustStopToShoot || (mustStopToShoot && !animator.GetBool("IsWalking")))
                    {
                        StartCoroutine(BurstFire());
                        fireCooldown = burstCooldown;
                    }
                }
            }
            else
            {
                MoveToUnblockView(currentTarget);
            }
        }
    }

    void HandlePreferredRangeMovement(float distance, Vector2 direction)
    {
        Vector2 movement = Vector2.zero;
        if (preferCloseRange && distance > attackRange * 0.6f)
            movement = direction;
        else if (preferMidRange && (distance < attackRange * 0.5f || distance > attackRange * 1.2f))
            movement = distance < attackRange ? -direction : direction;
        else if (preferLongRange && distance < attackRange * 0.8f)
            movement = -direction;

        if (movement != Vector2.zero)
        {
            Vector2 nextPos = (Vector2)transform.position + movement * moveSpeed * Time.deltaTime;
            TryMoveTo(movement, nextPos);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
    }

    void FindTarget()
    {
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        GameObject[] allies = GameObject.FindGameObjectsWithTag("Ally");
        GameObject[] vips = GameObject.FindGameObjectsWithTag("VIP");

        Transform closestAlly = allies.Select(a => a.transform)
            .Where(a => currentArea == null || currentArea.OverlapPoint(a.position))
            .OrderBy(t => Vector2.Distance(transform.position, t.position))
            .FirstOrDefault();

        Transform closestVIP = vips.Select(v => v.transform)
            .Where(v => currentArea == null || currentArea.OverlapPoint(v.position))
            .OrderBy(t => Vector2.Distance(transform.position, t.position))
            .FirstOrDefault();

        bool playerInArea = player != null && (currentArea == null || currentArea.OverlapPoint(player.position));
        float playerDist = playerInArea ? Vector2.Distance(transform.position, player.position) : Mathf.Infinity;
        float allyDist = closestAlly != null ? Vector2.Distance(transform.position, closestAlly.position) : Mathf.Infinity;
        float vipDist = closestVIP != null ? Vector2.Distance(transform.position, closestVIP.position) : Mathf.Infinity;

        switch (targetPriority)
        {
            case TargetPriority.PlayerFirst:
                if (playerDist <= detectionRange) currentTarget = player;
                else if (allyDist <= detectionRange) currentTarget = closestAlly;
                else if (vipDist <= detectionRange) currentTarget = closestVIP;
                else currentTarget = null;
                break;
            case TargetPriority.AllyFirst:
                if (allyDist <= detectionRange) currentTarget = closestAlly;
                else if (playerDist <= detectionRange) currentTarget = player;
                else if (vipDist <= detectionRange) currentTarget = closestVIP;
                else currentTarget = null;
                break;
            case TargetPriority.VIPFirst:
                if (vipDist <= detectionRange) currentTarget = closestVIP;
                else if (playerDist <= detectionRange) currentTarget = player;
                else if (allyDist <= detectionRange) currentTarget = closestAlly;
                else currentTarget = null;
                break;
            case TargetPriority.Balance:
                float minDist = Mathf.Min(playerDist, allyDist, vipDist);
                if (minDist == playerDist && playerDist <= detectionRange) currentTarget = player;
                else if (minDist == allyDist && allyDist <= detectionRange) currentTarget = closestAlly;
                else if (minDist == vipDist && vipDist <= detectionRange) currentTarget = closestVIP;
                else currentTarget = null;
                break;
        }
    }

    IEnumerator BurstFire()
    {
        for (int i = 0; i < bulletsPerBurst; i++)
        {
            ShootAtTarget();
            yield return new WaitForSeconds(1f / fireRate);
        }
    }

    void ShootAtTarget()
    {
        if (bulletPrefab == null || gunEndPoint == null || currentTarget == null) return;

        Vector2 shootDir = (currentTarget.position - gunEndPoint.position).normalized;
        float angle = Mathf.Atan2(shootDir.y, shootDir.x) * Mathf.Rad2Deg;
        float spread = Random.Range(-spreadAngle, spreadAngle);
        Quaternion bulletRotation = Quaternion.Euler(0f, 0f, angle + spread);

        GameObject bullet = Instantiate(bulletPrefab, gunEndPoint.position, bulletRotation);
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        if (rbBullet != null) rbBullet.linearVelocity = bullet.transform.right * 10f;

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.isEnemyBullet = true;
            float baseDamage = GetWeaponDamage();

            if (reduceDamageByDistance)
            {
                float distance = Vector2.Distance(currentTarget.position, transform.position);
                baseDamage *= Mathf.Clamp01(1f - (distance / attackRange));
            }
            bulletScript.damage = baseDamage * 1.5f; // boss lebih sakit
        }

        Destroy(bullet, 3f);
    }

    float GetWeaponDamage()
    {
        return weaponType switch
        {
            WeaponType.Sniper => 60f,
            WeaponType.SMG => 10f,
            WeaponType.LMG => 15f,
            WeaponType.BoltAction => 25f,
            WeaponType.AssaultRifle => 20f,
            _ => 15f
        };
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
        return hit.collider == null;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;

        // panggil flash merah
        hitFlash?.Flash();

        if (healthBarFill != null)
            healthBarFill.fillAmount = health / 200f;

        if (health <= 0)
        {
            isDead = true;
            SaveController.Instance?.RegisterEnemyDeath(bossID);

            QuestEvents.BossDefeated(gameObject.name);
            gameObject.SetActive(false);
        }
    }

    bool IsInsideMapBound(Vector2 pos)
    {
        return currentArea == null || currentArea.OverlapPoint(pos);
    }

    bool IsLineOfSightClear(Transform target)
    {
        Vector2 dir = (target.position - transform.position).normalized;
        float dist = Vector2.Distance(transform.position, target.position);
        return !Physics2D.Raycast(transform.position, dir, dist, obstacleLayer);
    }

    void RotateGun()
    {
        if (currentTarget == null || gunTransform == null) return;

        Vector2 direction = (currentTarget.position - gunTransform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        gunTransform.rotation = Quaternion.Euler(0, 0, angle);

        SpriteRenderer gunSprite = gunTransform.GetComponent<SpriteRenderer>();
        if (gunSprite != null)
            gunSprite.flipY = angle > 90f || angle < -90f;
    }

    void MoveToUnblockView(Transform target)
    {
        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        foreach (Vector2 dir in directions)
        {
            Vector2 candidatePos = (Vector2)transform.position + dir * moveSpeed * Time.deltaTime;

            if (IsInsideMapBound(candidatePos) && CanMoveToPosition(candidatePos))
            {
                Vector2 direction = (target.position - (Vector3)candidatePos).normalized;
                float dist = Vector2.Distance(candidatePos, target.position);

                if (!Physics2D.Raycast(candidatePos, direction, dist, obstacleLayer))
                {
                    rb.MovePosition(candidatePos);
                    animator.SetBool("IsWalking", true);
                    animator.SetFloat("InputX", dir.x);
                    animator.SetFloat("InputY", dir.y);
                    lastMoveDir = dir;
                    animator.SetFloat("LastInputX", lastMoveDir.x);
                    animator.SetFloat("LastInputY", lastMoveDir.y);
                    return;
                }
            }
        }
        animator.SetBool("IsWalking", false);
    }
}


