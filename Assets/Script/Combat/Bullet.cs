using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10f;
    public bool isEnemyBullet = false;

    // Tambahkan flag untuk debug mode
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
            // PERBAIKAN: Gunakan LogWarning bukan LogError
            Debug.LogWarning("Bullet tidak memiliki collider! Menambahkan CircleCollider2D...");
            CircleCollider2D newCollider = gameObject.AddComponent<CircleCollider2D>();
            newCollider.isTrigger = true;
            newCollider.radius = 0.1f;
        }

        // Debug lebih jarang dengan kondisional
        if (showDebug)
        {
            Debug.Log(isEnemyBullet ? "Ini adalah bullet enemy" : "Ini adalah bullet player");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // PERBAIKAN: Kurangi Debug.Log, hanya tampilkan jika showDebug = true
        if (showDebug)
        {
            Debug.Log($"Bullet menabrak: {collision.gameObject.name} dengan tag: {collision.tag}");
        }

        if (isEnemyBullet && collision.CompareTag("Player"))
        {
            if (showDebug) Debug.Log("Bullet enemy mengenai player!");
            PlayerAimWeapon player = collision.GetComponent<PlayerAimWeapon>();
            if (player != null)
            {
                player.TakeDamage(damage);
                if (showDebug) Debug.Log($"Damage {damage} diberikan ke player. Health sekarang: {player.GetCurrentHealth()}");
                Destroy(gameObject);
            }

            else
            {
                // PERBAIKAN: Gunakan LogWarning bukan LogError
                Debug.LogWarning("PlayerController tidak ditemukan pada objek dengan tag Player!");
            }
        }
        else if (isEnemyBullet && collision.CompareTag("Ally"))
        {
            if (showDebug) Debug.Log("Bullet enemy mengenai ally!");

            AllyController ally = collision.GetComponent<AllyController>();
            if (ally != null)
            {
                ally.TakeDamage(damage);
                if (showDebug) Debug.Log($"Damage {damage} diberikan ke ally. Health sekarang: {ally.health}");
                Destroy(gameObject);
            }
        }

        else if (!isEnemyBullet && collision.CompareTag("Enemy"))
        {
            if (showDebug) Debug.Log("Bullet player mengenai enemy!");

            // Tambahan:
            New2EnemyController new2Enemy = collision.GetComponent<New2EnemyController>();
            if (new2Enemy != null)
            {
                new2Enemy.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            // Jika pakai NewEnemyController
            NewEnemyController newEnemy = collision.GetComponent<NewEnemyController>();
            if (newEnemy != null)
            {
                newEnemy.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            // Jika pakai EnemyController lama
            EnemyController enemy = collision.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        else if (isEnemyBullet && collision.CompareTag("VIP"))
        {
            VIPController vip = collision.GetComponent<VIPController>();
            if (vip != null)
            {
                //vip.TakeDamage(damage);
                if (showDebug) Debug.Log($"Damage {damage} diberikan ke VIP.");
                Destroy(gameObject);
            }
        }
        else if (!isEnemyBullet && collision.CompareTag("Boss"))
        {
            BossController boss = collision.GetComponent<BossController>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                if (showDebug) Debug.Log($"Damage {damage} diberikan ke Boss.");
                Destroy(gameObject);
            }
        }

        else if (collision.CompareTag("Obstacle"))

        {
            Destroy(gameObject);
        }
    }

    // Visualisasi hanya saat dibutuhkan
    void OnDrawGizmos()
    {
        // Draw gizmo hanya dalam editor
#if UNITY_EDITOR
        Gizmos.color = isEnemyBullet ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
#endif
    }
}

