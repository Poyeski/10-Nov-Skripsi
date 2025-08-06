using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public float health = 50f;
    public int pointValue = 10;
    public float moveSpeed = 3f;
    public bool isRanged = false;

    [Header("Combat")]
    public float meleeDamage = 10f;
    public float meleeRate = 1f;
    public float meleeRange = 1.5f;
    public float rangedDamage = 5f;
    public float rangedRate = 2f;
    public float detectionRange = 10f;
    public float attackRange = 5f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Animation")]
    public float attackAnimationDuration = 0.5f; // Durasi animasi attack
    private Vector2 lastMoveInput = Vector2.down; // default ke bawah
    private Vector2 lastDirection = Vector2.down;



    [Header("Debug")]
    public bool showDebug = false;

    private Transform player;
    private float nextAttackTime = 0f;
    private float attackAnimationEndTime = 0f; // Waktu saat animasi attack berakhir
    private Rigidbody2D rb;
    private Image healthBarImage;
    private Animator animator;
    private bool isDead = false;
    private bool isAttacking = false;

    [Header("Weapon Visual")]
    public Transform gunTransform;
    public Transform gunEndPoint;
    public SpriteRenderer gunSpriteRenderer;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("Player tidak ditemukan! Enemy tidak akan bergerak.");
        }

        healthBarImage = GetComponentInChildren<Image>();

        if (firePoint == null && isRanged)
        {
            GameObject firePointObj = new GameObject("FirePoint");
            firePointObj.transform.SetParent(transform);
            firePointObj.transform.localPosition = Vector3.right * 0.5f;
            firePoint = firePointObj.transform;
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            // PERBAIKAN: Gunakan LogWarning bukan LogError
            Debug.LogWarning("Animator tidak ditemukan pada Enemy! Animation tidak akan berjalan.");
        }
        else if (showDebug)
        {
            Debug.Log("Animator ditemukan pada " + gameObject.name);
        }



        if (gunTransform == null)
            gunTransform = transform.Find("Aim/Visual/Gun");

        if (gunEndPoint == null)
            gunEndPoint = transform.Find("Aim/Visual/GunEndPosition");

        if (gunTransform != null && gunSpriteRenderer == null)
            gunSpriteRenderer = gunTransform.GetComponent<SpriteRenderer>();



    }

    void Update()
    {
        if (player == null || isDead)
            return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Vector2 direction = (player.position - transform.position).normalized;

        // AI logic
        bool isMoving = false;
        bool isInRange = false;

        // Cek apakah sedang dalam animasi attack
        if (isAttacking)
        {
            if (Time.time >= attackAnimationEndTime)
            {
                isAttacking = false;
            }
            else
            {
                // Tetap dalam state attack sampai animasi selesai
                isInRange = true;
                isMoving = false;
            }
        }
        // Logika normal jika tidak sedang attack
        else if (distanceToPlayer <= meleeRange)
        {
            // In melee range - attack if cooldown is ready
            isInRange = true;
            isMoving = false;

            if (Time.time >= nextAttackTime)
            {
                MeleeAttack();
                // Set flag attacking untuk mempertahankan animasi
                isAttacking = true;
                attackAnimationEndTime = Time.time + attackAnimationDuration;
            }
        }
        else if (isRanged && distanceToPlayer <= attackRange)
        {
            // In ranged attack range - shoot if cooldown is ready
            isInRange = true;
            isMoving = false;

            if (Time.time >= nextAttackTime)
            {
                RangedAttack();
                // Set flag attacking untuk mempertahankan animasi
                isAttacking = true;
                attackAnimationEndTime = Time.time + attackAnimationDuration;
            }

            // Back away if too close
            if (distanceToPlayer < meleeRange + 1f && !isAttacking)
            {
                isMoving = true;
                isInRange = false;
                rb.MovePosition(rb.position - direction * moveSpeed * Time.deltaTime);
            }
        }
        else if (distanceToPlayer <= detectionRange)
        {
            // Player detected but not in attack range - move toward player
            isMoving = true;
            isInRange = false;
            rb.MovePosition(rb.position + direction * moveSpeed * Time.deltaTime);
        }

        // Update animator
        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
            animator.SetBool("isInRange", isInRange);
            animator.SetFloat("InputX", direction.x); //seblmnya MoveX
            animator.SetFloat("InputY", direction.y); //seblmnya MoveY

            // PERBAIKAN: Batasi debug message per frame
            if (showDebug && Time.frameCount % 30 == 0) // Hanya log setiap 30 frame
            {
                Debug.Log($"Enemy Animation - IsMove: {isMoving}, IsInRange: {isInRange}, " +
                          $"MoveX: {direction.x:F2}, MoveY: {direction.y:F2}, isAttacking: {isAttacking}");
            }
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", isMoving);

            if (isMoving)
            {
                animator.SetFloat("InputX", direction.x);
                animator.SetFloat("InputY", direction.y);

                lastMoveInput = direction;
            }

            animator.SetFloat("LastInputX", lastMoveInput.x);
            animator.SetFloat("LastInputY", lastMoveInput.y);
        }

        // --- Rotasi senjata musuh menghadap ke player ---
        if (gunTransform != null && player != null)
        {
            Vector3 dir = (player.position - gunTransform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            gunTransform.eulerAngles = new Vector3(0, 0, angle);

            if (gunSpriteRenderer != null)
                gunSpriteRenderer.flipY = (angle > 90 || angle < -90);
        }


    }

    void MeleeAttack()
    {
        nextAttackTime = Time.time + meleeRate;

        if (showDebug) Debug.Log("Enemy melakukan serangan melee!");

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer <= meleeRange)
        {
            PlayerAimWeapon playerAimWeapon = player.GetComponent<PlayerAimWeapon>();
            if (playerAimWeapon != null)
            {
                playerAimWeapon.TakeDamage(meleeDamage);
            }
        }
    }

    void RangedAttack()
    {
        Debug.Log("Enemy menembak!");

        if (bulletPrefab == null || firePoint == null) return;

        nextAttackTime = Time.time + rangedRate;

        Vector2 spawnPos = gunEndPoint != null ? (Vector2)gunEndPoint.position : (Vector2)firePoint.position;
        Vector2 directionToPlayer = ((Vector2)player.position - (Vector2)firePoint.position).normalized;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            bulletRb.linearVelocity = directionToPlayer * 10f;
        }

        // Configure bullet
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.isEnemyBullet = true;
            bulletScript.damage = rangedDamage;
        }

        Destroy(bullet, 3f);

        Debug.Log("Enemy menembak!");
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        UpdateHealthBar();

        if (health <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBarImage != null)
        {
            healthBarImage.fillAmount = health / 50f; // Assuming max health is 50
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (showDebug) Debug.Log($"Enemy died! Worth {pointValue} points");

        // Add points to score

        //GameController gm = Object.FindAnyObjectByType<GameController>();
        //if (gm != null)
        //{
        //    gm.AddPoints(pointValue);
        //}

        // Disable components but keep animations
        if (rb != null) rb.simulated = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Set death animation
        if (animator != null)
        {
            animator.SetBool("IsDeath", true);
        }

        // Destroy after animation completes
        Destroy(gameObject, 1f);
    }

    // Debug visualization
    void OnDrawGizmosSelected()
    {
        // Detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Melee range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
    }
}