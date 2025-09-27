using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq;

public class BossController : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] public string bossID; // isi unik manual di Inspector

    [Header("General Settings")]
    public float moveSpeed = 2f;
    public float health = 100f; // Boss lebih tebal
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

    public enum TargetPriority { PlayerFirst, AllyFirst, VIPFirst, Balance }

    [Header("Target Settings")]
    public TargetPriority targetPriority = TargetPriority.PlayerFirst;

    private Transform currentTarget;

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
                    if (showDebug) Debug.Log("[Boss] Spawn di area: " + area.gameObject.name);
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            animator.SetBool("IsWalking", false); // pastikan anim jalan stop
            return; // langsung keluar, stop semua logic
        }

        if (health <= 0) return;

        FindTarget();

        if (currentTarget == null)
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        float distanceToTarget = Vector2.Distance(currentTarget.position, transform.position);
        Vector2 direction = (currentTarget.position - transform.position).normalized;
        Vector2 nextPos = (Vector2)transform.position + direction * moveSpeed * Time.deltaTime;

        // Movement preference
        if (preferCloseRange && distanceToTarget > attackRange * 0.6f)
        {
            TryMoveTo(direction, nextPos);
        }
        else if (preferMidRange && (distanceToTarget < attackRange * 0.5f || distanceToTarget > attackRange * 1.2f))
        {
            Vector2 preferredDir = distanceToTarget < attackRange ? -direction : direction;
            TryMoveTo(preferredDir, (Vector2)transform.position + preferredDir * moveSpeed * Time.deltaTime);
        }
        else if (preferLongRange && distanceToTarget < attackRange * 0.8f)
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
            Vector2 aimDir = (currentTarget.position - gunTransform.position).normalized;
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            gunTransform.rotation = Quaternion.Euler(0, 0, angle);

            SpriteRenderer gunSprite = gunTransform.GetComponent<SpriteRenderer>();
            if (gunSprite != null)
                gunSprite.flipY = (angle > 90 || angle < -90);
        }

        // Shooting
        float effectiveAttackRange = attackRange * 1.25f;
        if (distanceToTarget <= effectiveAttackRange)
        {
            if (IsLineOfSightClear(currentTarget))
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
            else
            {
                MoveToUnblockView(currentTarget);
            }
        }
    }

    void FindTarget()
    {
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        GameObject[] allies = GameObject.FindGameObjectsWithTag("Ally");
        GameObject[] vips = GameObject.FindGameObjectsWithTag("VIP");

        Transform closestAlly = allies
            .Select(a => a.transform)
            .Where(a => currentArea != null && currentArea.OverlapPoint(a.position))
            .OrderBy(t => Vector2.Distance(transform.position, t.position))
            .FirstOrDefault();

        Transform closestVIP = vips
            .Select(v => v.transform)
            .Where(v => currentArea != null && currentArea.OverlapPoint(v.position))
            .OrderBy(t => Vector2.Distance(transform.position, t.position))
            .FirstOrDefault();

        bool playerInArea = player != null && currentArea != null && currentArea.OverlapPoint(player.position);
        float playerDist = player != null && playerInArea ? Vector2.Distance(transform.position, player.position) : Mathf.Infinity;
        float allyDist = closestAlly != null ? Vector2.Distance(transform.position, closestAlly.position) : Mathf.Infinity;
        float vipDist = closestVIP != null ? Vector2.Distance(transform.position, closestVIP.position) : Mathf.Infinity;

        switch (targetPriority)
        {
            case TargetPriority.PlayerFirst:
                if (player != null && playerDist <= detectionRange) currentTarget = player;
                else if (closestAlly != null && allyDist <= detectionRange) currentTarget = closestAlly;
                else if (closestVIP != null && vipDist <= detectionRange) currentTarget = closestVIP;
                else currentTarget = null;
                break;

            case TargetPriority.AllyFirst:
                if (closestAlly != null && allyDist <= detectionRange) currentTarget = closestAlly;
                else if (player != null && playerDist <= detectionRange) currentTarget = player;
                else if (closestVIP != null && vipDist <= detectionRange) currentTarget = closestVIP;
                else currentTarget = null;
                break;

            case TargetPriority.VIPFirst:
                if (closestVIP != null && vipDist <= detectionRange) currentTarget = closestVIP;
                else if (player != null && playerDist <= detectionRange) currentTarget = player;
                else if (closestAlly != null && allyDist <= detectionRange) currentTarget = closestAlly;
                else currentTarget = null;
                break;

            case TargetPriority.Balance:
                float minDist = Mathf.Min(playerDist, allyDist, vipDist);
                if (minDist <= detectionRange)
                {
                    if (minDist == playerDist) currentTarget = player;
                    else if (minDist == allyDist) currentTarget = closestAlly;
                    else currentTarget = closestVIP;
                }
                else
                {
                    currentTarget = null;
                }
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
        if (rbBullet != null)
            rbBullet.linearVelocity = bullet.transform.right * 10f;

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
            bulletScript.damage = baseDamage;
        }

        Destroy(bullet, 3f);
    }

    float GetWeaponDamage()
    {
        return weaponType switch
        {
            WeaponType.Sniper => 40f,
            WeaponType.SMG => 6f,
            WeaponType.LMG => 8f,
            WeaponType.BoltAction => 15f,
            WeaponType.AssaultRifle => 10f,
            _ => 10f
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

    //public void TakeDamage(float damage)
    //{
    //    health -= damage;
    //    if (healthBarFill != null)
    //        healthBarFill.fillAmount = health / 100f;

    //    StartCoroutine(FlashRed());

    //    if (health <= 0)
    //        Destroy(gameObject);
    //}

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            QuestEvents.BossDefeated(gameObject.name);
            Destroy(gameObject);
        }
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

    bool IsLineOfSightClear(Transform target)
    {
        if (target == null) return false;

        Vector2 dir = (target.position - transform.position).normalized;
        float dist = Vector2.Distance(transform.position, target.position);
        return !Physics2D.Raycast(transform.position, dir, dist, obstacleLayer);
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

