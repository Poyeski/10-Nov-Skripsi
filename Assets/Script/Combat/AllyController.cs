using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq;

public class AllyController : MonoBehaviour
{
    [Header("Ally Settings")]
    [SerializeField] public string allyID; // isi unik manual di Inspector
    private bool isDead = false;
    public bool IsDead => isDead || health <= 0;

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

    [Header("Follow Player")]
    public bool followPlayer = true;
    public Transform player;
    [Tooltip("Jarak minimum Ally ke Player saat mengikuti")]
    public float followMinDistance = 1.5f; // bisa diatur di inspector

    [Header("Enemy Search Mode")]
    public bool useBoundaryDetection = false;
    public GameObject mapBound;
    private BoxCollider2D currentArea;

    [Header("Friendly Fire")]
    public bool allowFriendlyFire = false;

    [Header("Weapon Settings")]
    public int bulletsPerBurst = 1;
    public float burstCooldown = 1f;
    public float spreadAngle = 0f;
    public bool mustStopToShoot = false;
    public bool reduceDamageByDistance = false;

    [Header("Prefer Range")]
    public bool preferCloseRange = false;
    public bool preferMidRange = false;
    public bool preferLongRange = false;

    public enum WeaponType { Sniper, SMG, LMG, BoltAction, AssaultRifle }
    [Header("Weapon Type")]
    public WeaponType weaponType;

    public enum TargetPriority { EnemyFirst, BossFirst, Balance }
    [Header("Targeting Priority")]
    public TargetPriority targetPriority = TargetPriority.EnemyFirst;

    [Header("Animator & Layers")]
    public Animator animator;
    public LayerMask obstacleLayer;

    private Rigidbody2D rb;
    private float fireCooldown;
    private Transform currentTarget;
    private SpriteRenderer spriteRenderer;
    private Vector2 lastMoveDir = Vector2.right;

    private Color originalColor;
    private bool isFlashing = false;

    //void Start()
    //{
    //    rb = GetComponent<Rigidbody2D>();
    //    rb.gravityScale = 0f;
    //    rb.constraints = RigidbodyConstraints2D.FreezeRotation;


    //    spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    //    if (animator == null) animator = GetComponent<Animator>();

    //    gunTransform ??= transform.Find("Gun");
    //    gunEndPoint ??= transform.Find("Gun/GunEndPointPosition");

    //    fireCooldown = 0f;

    //    if (useBoundaryDetection && mapBound != null)
    //    {
    //        foreach (BoxCollider2D area in mapBound.GetComponentsInChildren<BoxCollider2D>())
    //        {
    //            if (area.OverlapPoint(transform.position))
    //            {
    //                currentArea = area;
    //                break;
    //            }
    //        }
    //    }
    //    if (spriteRenderer != null)
    //        originalColor = spriteRenderer.color;
    //}

    //void Update()
    //{
    //    if (PauseController.IsGamePaused)
    //    {
    //        animator.SetBool("IsWalking", false); // pastikan anim jalan stop
    //        return; // langsung keluar, stop semua logic
    //    }

    //    if (health <= 0 || player == null) return;

    //    FindTarget();

    //    if (currentTarget == null)
    //    {
    //        FollowPlayerMovement();
    //        return;
    //    }

    //    float distance = Vector2.Distance(transform.position, currentTarget.position);
    //    Vector2 direction = (currentTarget.position - transform.position).normalized;

    //    HandlePreferredRangeMovement(distance, direction);

    //    float effectiveAttackRange = attackRange * 1.25f;
    //    if (distance <= effectiveAttackRange && IsLineOfSightClear(currentTarget))
    //    {
    //        fireCooldown -= Time.deltaTime;
    //        if (fireCooldown <= 0f)
    //        {
    //            StartCoroutine(BurstFire());
    //            fireCooldown = burstCooldown;
    //        }
    //    }
    //    else
    //    {
    //        MoveToUnblockView(currentTarget);
    //    }

    //    RotateGun();
    //}

    void Awake()
    {
        if (string.IsNullOrEmpty(allyID))
            allyID = $"{gameObject.scene.name}_{gameObject.name}_{System.Guid.NewGuid()}";
    }

    void Start()
    {
        var allyData = SaveController.Instance?.GetAllyState(allyID);
        if (allyData != null && allyData.isDead)
        {
            gameObject.SetActive(false);
        }

        // Ambil Player otomatis dari Core
        if (followPlayer && player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                player = p.transform;
            }
            else
            {
                Debug.LogWarning($"{gameObject.name} gagal menemukan Player di scene!");
            }
        }

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        if (gunTransform == null) gunTransform = transform.Find("Gun");
        if (gunEndPoint == null) gunEndPoint = transform.Find("Gun/GunEndPointPosition");

        if (spriteRenderer != null) originalColor = spriteRenderer.color;
        fireCooldown = 0f;

        if (useBoundaryDetection && mapBound != null)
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

        if (isDead || health <= 0 || player == null) return;

        FindTarget();

        if (currentTarget == null)
        {
            FollowPlayerMovement();
            return;
        }

        float distance = Vector2.Distance(transform.position, currentTarget.position);
        Vector2 direction = (currentTarget.position - transform.position).normalized;

        HandlePreferredRangeMovement(distance, direction);
        RotateGun();

        float effectiveAttackRange = attackRange * 1.25f;
        if (distance <= effectiveAttackRange && IsLineOfSightClear(currentTarget))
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
    //void Update()
    //{
    //    if (PauseController.IsGamePaused)
    //    {
    //        animator.SetBool("IsWalking", false);
    //        return;
    //    }

    //    if (isDead || health <= 0) return; // ❌ jangan cek player kalau followPlayer = false

    //    FindTarget();

    //    if (currentTarget == null)
    //    {
    //        if (followPlayer && player != null)
    //            FollowPlayerMovement();
    //        return;
    //    }

    //    float distance = Vector2.Distance(transform.position, currentTarget.position);
    //    Vector2 direction = (currentTarget.position - transform.position).normalized;

    //    HandlePreferredRangeMovement(distance, direction);
    //    RotateGun();

    //    float effectiveAttackRange = attackRange * 1.25f;
    //    if (distance <= effectiveAttackRange && IsLineOfSightClear(currentTarget))
    //    {
    //        fireCooldown -= Time.deltaTime;
    //        if (fireCooldown <= 0f)
    //        {
    //            if (!mustStopToShoot || (mustStopToShoot && !animator.GetBool("IsWalking")))
    //            {
    //                StartCoroutine(BurstFire());
    //                fireCooldown = burstCooldown;
    //            }
    //        }
    //    }
    //    else
    //    {
    //        MoveToUnblockView(currentTarget);
    //    }
    //}


    void FollowPlayerMovement()
    {
        if (!followPlayer) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Jangan mendekat jika sudah dalam jarak minimum
        if (distanceToPlayer <= followMinDistance)
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        Vector2 dirToPlayer = (player.position - transform.position).normalized;
        Vector2 targetPos = (Vector2)transform.position + dirToPlayer * moveSpeed * Time.deltaTime;

        if (CanMoveToPosition(targetPos))
        {
            rb.MovePosition(targetPos);
            UpdateAnimation(dirToPlayer);
        }
        else
        {
            animator.SetBool("IsWalking", false);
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
            Vector2 moveTo = (Vector2)transform.position + movement * moveSpeed * Time.deltaTime;
            if (CanMoveToPosition(moveTo)) rb.MovePosition(moveTo);
        }
    }

    void FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject[] bosses = GameObject.FindGameObjectsWithTag("Boss");

        Transform closestEnemy = enemies
            .Select(e => e.transform)
            .Where(e => !useBoundaryDetection || IsInsideMapBound(e.position))
            .OrderBy(e => Vector2.Distance(transform.position, e.position))
            .FirstOrDefault();

        Transform closestBoss = bosses
            .Select(b => b.transform)
            .Where(b => !useBoundaryDetection || IsInsideMapBound(b.position))
            .OrderBy(b => Vector2.Distance(transform.position, b.position))
            .FirstOrDefault();

        float enemyDist = closestEnemy != null ? Vector2.Distance(transform.position, closestEnemy.position) : Mathf.Infinity;
        float bossDist = closestBoss != null ? Vector2.Distance(transform.position, closestBoss.position) : Mathf.Infinity;

        switch (targetPriority)
        {
            case TargetPriority.EnemyFirst:
                currentTarget = enemyDist <= detectionRange ? closestEnemy :
                                (bossDist <= detectionRange ? closestBoss : null);
                break;

            case TargetPriority.BossFirst:
                currentTarget = bossDist <= detectionRange ? closestBoss :
                                (enemyDist <= detectionRange ? closestEnemy : null);
                break;

            case TargetPriority.Balance:
                if (enemyDist <= detectionRange || bossDist <= detectionRange)
                    currentTarget = enemyDist <= bossDist ? closestEnemy : closestBoss;
                else
                    currentTarget = null;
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
        Quaternion rot = Quaternion.Euler(0f, 0f, angle + spread);

        GameObject bullet = Instantiate(bulletPrefab, gunEndPoint.position, rot);
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        if (rbBullet != null)
            rbBullet.linearVelocity = bullet.transform.right * 10f;

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.isEnemyBullet = false;
            bulletScript.damage = GetWeaponDamage();
        }

        Destroy(bullet, 3f);
    }

    float GetWeaponDamage()
    {
        float baseDmg = weaponType switch
        {
            WeaponType.Sniper => 40f,
            WeaponType.SMG => 6f,
            WeaponType.LMG => 8f,
            WeaponType.BoltAction => 15f,
            WeaponType.AssaultRifle => 10f,
            _ => 10f
        };

        if (reduceDamageByDistance && currentTarget != null)
        {
            float dist = Vector2.Distance(transform.position, currentTarget.position);
            baseDmg *= Mathf.Clamp01(1f - (dist / attackRange));
        }

        return baseDmg;
    }

    void RotateGun()
    {
        if (gunTransform == null || currentTarget == null) return;
        Vector2 aimDir = (currentTarget.position - gunTransform.position).normalized;
        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        gunTransform.rotation = Quaternion.Euler(0, 0, angle);

        var sr = gunTransform.GetComponent<SpriteRenderer>();
        if (sr != null) sr.flipY = angle > 90 || angle < -90;
    }

    void MoveToUnblockView(Transform target)
    {
        Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        foreach (Vector2 dir in dirs)
        {
            Vector2 candidate = (Vector2)transform.position + dir * moveSpeed * Time.deltaTime;
            if (CanMoveToPosition(candidate) && IsInsideMapBound(candidate))
            {
                Vector2 toTarget = (target.position - (Vector3)candidate).normalized;
                float dist = Vector2.Distance(candidate, target.position);

                if (!Physics2D.Raycast(candidate, toTarget, dist, obstacleLayer))
                {
                    rb.MovePosition(candidate);
                    UpdateAnimation(dir);
                    return;
                }
            }
        }

        animator.SetBool("IsWalking", false);
    }

    void UpdateAnimation(Vector2 dir)
    {
        if (animator == null) return;
        animator.SetBool("IsWalking", true);
        animator.SetFloat("InputX", dir.x);
        animator.SetFloat("InputY", dir.y);
        lastMoveDir = dir;
        animator.SetFloat("LastInputX", lastMoveDir.x);
        animator.SetFloat("LastInputY", lastMoveDir.y);
    }

    bool CanMoveToPosition(Vector2 targetPos)
    {
        Vector2 dir = (targetPos - (Vector2)transform.position).normalized;
        float dist = Vector2.Distance(transform.position, targetPos);
        return !Physics2D.Raycast(transform.position, dir, dist, obstacleLayer);
    }

    bool IsLineOfSightClear(Transform target)
    {
        Vector2 dir = (target.position - transform.position).normalized;
        float dist = Vector2.Distance(transform.position, target.position);
        return !Physics2D.Raycast(transform.position, dir, dist, obstacleLayer);
    }

    bool IsInsideMapBound(Vector2 pos)
    {
        return currentArea == null || currentArea.OverlapPoint(pos);
    }

    //public void TakeDamage(float damage)
    //{
    //    health -= damage;
    //    if (healthBarFill != null)
    //        healthBarFill.fillAmount = health / 50f;

    //    StartCoroutine(FlashRed());
    //    if (health <= 0) Destroy(gameObject);
    //}
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        if (healthBarFill != null)
            healthBarFill.fillAmount = health / 50f;

        StartCoroutine(FlashRed());
        if (health <= 0)
        {
            isDead = true;
            SaveController.Instance?.RegisterAllyDeath(allyID);
            gameObject.SetActive(false);
        }
    }
    //IEnumerator FlashRed()
    //{
    //    if (isFlashing) yield break; // 🔹 cegah tumpang tindih
    //    isFlashing = true;

    //    if (spriteRenderer != null)
    //    {
    //        spriteRenderer.color = Color.red;
    //        yield return new WaitForSeconds(0.1f); // durasi flash
    //        spriteRenderer.color = originalColor;
    //    }

    //    isFlashing = false;
    //}
    IEnumerator FlashRed()
    {
        if (isFlashing) yield break;
        isFlashing = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
        }

        isFlashing = false;
    }
}
