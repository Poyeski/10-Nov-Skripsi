using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10f;
    public bool isEnemyBullet = false;

    private Rigidbody2D rb;
    private Vector2 savedVelocity;

    [Header("Debug")]
    public bool showDebug = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Pastikan collider sebagai trigger
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null && !collider.isTrigger)
        {
            collider.isTrigger = true;
            if (showDebug) Debug.Log("Mengubah collider bullet menjadi trigger");
        }
        else if (collider == null)
        {
            Debug.LogWarning("Bullet tidak memiliki collider! Menambahkan CircleCollider2D...");
            CircleCollider2D newCollider = gameObject.AddComponent<CircleCollider2D>();
            newCollider.isTrigger = true;
            newCollider.radius = 0.1f;
        }

        if (showDebug)
        {
            Debug.Log(isEnemyBullet ? "Ini adalah bullet enemy/boss" : "Ini adalah bullet player/ally/VIP");
        }
    }
    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            if (rb != null && rb.linearVelocity != Vector2.zero)
            {
                savedVelocity = rb.linearVelocity;
                rb.linearVelocity = Vector2.zero; // hentikan gerak
            }
        }
        else
        {
            if (rb != null && rb.linearVelocity == Vector2.zero && savedVelocity != Vector2.zero)
            {
                rb.linearVelocity = savedVelocity; // lanjutkan gerak
                savedVelocity = Vector2.zero;      // reset biar gak dobel
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (showDebug)
        {
            Debug.Log($"Bullet menabrak: {collision.gameObject.name} dengan tag: {collision.tag}");
        }

        bool isFriendly = collision.CompareTag("Player") || collision.CompareTag("Ally") || collision.CompareTag("VIP");
        bool isEnemyType = collision.CompareTag("Enemy") || collision.CompareTag("Boss");

        // Filter damage
        if (isEnemyBullet && !isFriendly) return;
        if (!isEnemyBullet && !isEnemyType && !collision.CompareTag("ShootableObject") && !collision.CompareTag("Obstacle")) return;

        // ======== DAMAGE EXECUTION ========
        if (isEnemyBullet)
        {
            if (collision.CompareTag("Player"))
            {
                var player = collision.GetComponent<PlayerAimWeapon>();
                if (player != null) player.TakeDamage(damage);
            }
            else if (collision.CompareTag("Ally"))
            {
                var ally = collision.GetComponent<AllyController>();
                if (ally != null) ally.TakeDamage(damage);
            }
            else if (collision.CompareTag("VIP"))
            {
                var vip = collision.GetComponent<VIPController>();
                if (vip != null) vip.TakeDamage(damage);
            }
        }
        else // Peluru dari Player / Ally / VIP
        {
            if (collision.CompareTag("Enemy"))
            {
                var new2Enemy = collision.GetComponent<New2EnemyController>();
                if (new2Enemy != null) new2Enemy.TakeDamage(damage);
            }
            else if (collision.CompareTag("Boss"))
            {
                var boss = collision.GetComponent<BossController>();
                if (boss != null) boss.TakeDamage(damage);
            }
            else if (collision.CompareTag("ShootableObject"))
            {
                var target = collision.GetComponent<QuestTargetID>();
                if (target != null)
                {
                    Debug.Log($"[Bullet] Menembak QuestTarget: {target.targetID}");
                }
                else
                {
                    Debug.LogWarning("[Bullet] ShootableObject tapi tidak ada QuestTargetID!");
                }

                // Panggil event baru untuk quest
                QuestEvents.ObjectShotObject(collision.gameObject);
                //QuestEvents.OnObjectShotObject?.Invoke(collision.gameObject);



            }
        }



        // ======== HANCURKAN PELURU SETELAH HIT VALID ========
        if (isFriendly || isEnemyType || collision.CompareTag("ShootableObject") || collision.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = isEnemyBullet ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
    }
#endif
}
