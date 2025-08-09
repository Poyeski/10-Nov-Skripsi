using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10f;
    public bool isEnemyBullet = false;

    [Header("Debug")]
    public bool showDebug = false;

    void Start()
    {
        // Pastikan bullet memiliki Collider2D sebagai trigger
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

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (showDebug)
        {
            Debug.Log($"Bullet menabrak: {collision.gameObject.name} dengan tag: {collision.tag}");
        }

        // ===============================
        // RULE DAMAGE FILTER
        // ===============================
        bool isFriendly = collision.CompareTag("Player") || collision.CompareTag("Ally") || collision.CompareTag("VIP");
        bool isEnemyType = collision.CompareTag("Enemy") || collision.CompareTag("Boss");

        // Enemy/Boss hanya boleh damage Player, Ally, VIP
        if (isEnemyBullet && !isFriendly)
            return;

        // Player/Ally/VIP hanya boleh damage Enemy, Boss
        if (!isEnemyBullet && !isEnemyType)
            return;
        // ===============================

        // DAMAGE EXECUTION
        if (isEnemyBullet)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerAimWeapon player = collision.GetComponent<PlayerAimWeapon>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                    if (showDebug) Debug.Log($"Damage {damage} diberikan ke Player. Health sekarang: {player.GetCurrentHealth()}");
                }
                else
                {
                    Debug.LogWarning("PlayerAimWeapon tidak ditemukan pada Player!");
                }
            }
            else if (collision.CompareTag("Ally"))
            {
                AllyController ally = collision.GetComponent<AllyController>();
                if (ally != null)
                {
                    ally.TakeDamage(damage);
                    if (showDebug) Debug.Log($"Damage {damage} diberikan ke Ally. Health sekarang: {ally.health}");
                }
            }
            else if (collision.CompareTag("VIP"))
            {
                VIPController vip = collision.GetComponent<VIPController>();
                if (vip != null)
                {
                    vip.TakeDamage(damage);
                    if (showDebug) Debug.Log($"Damage {damage} diberikan ke VIP.");
                }
            }
        }
        else // Bullet dari Player / Ally / VIP
        {
            if (collision.CompareTag("Enemy"))
            {
                // Cek semua kemungkinan Enemy Controller
                New2EnemyController new2Enemy = collision.GetComponent<New2EnemyController>();
                if (new2Enemy != null)
                {
                    new2Enemy.TakeDamage(damage);
                    return;
                }

                NewEnemyController newEnemy = collision.GetComponent<NewEnemyController>();
                if (newEnemy != null)
                {
                    newEnemy.TakeDamage(damage);
                    return;
                }

                EnemyController enemy = collision.GetComponent<EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
            else if (collision.CompareTag("Boss"))
            {
                BossController boss = collision.GetComponent<BossController>();
                if (boss != null)
                {
                    boss.TakeDamage(damage);
                    if (showDebug) Debug.Log($"Damage {damage} diberikan ke Boss.");
                }
            }
            else if (!isEnemyBullet && collision.CompareTag("ShootableObject"))
            {
                QuestEvents.ObjectShot(collision.gameObject.name);
                Destroy(gameObject);
            }

        }

        // Hancurkan peluru setelah kena target
        Destroy(gameObject);

        // Hancurkan peluru kalau kena obstacle
        if (collision.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }

    void OnDrawGizmos()
    {
#if UNITY_EDITOR
        Gizmos.color = isEnemyBullet ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
#endif
    }
}
