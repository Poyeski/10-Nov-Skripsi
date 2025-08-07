// Revisi script PlayerAimWeapon.cs dengan fitur:
// - Burst fire
// - Spread angle (peluru menyebar)
// - Cooldown antar burst
// - Damage scaling berdasarkan jarak
// - Tidak bisa menembak saat bergerak (opsional)

using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerAimWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform aimTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private SpriteRenderer gunSpriteRenderer;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform weaponVisualHolder;
    public Image healthBarImage;

    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Weapon Settings")]
    public WeaponType weaponType;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float aimDepth = 10f;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private bool mustStopToShoot = false;

    [Header("Burst Settings")]
    [SerializeField] private bool isBurstFire = false;
    [SerializeField] private int burstCount = 3;
    [SerializeField] private float burstDelay = 0.1f;

    [Header("Spread Settings")]
    [SerializeField] private float spreadAngle = 3f;

    private float nextFireTime = 0f;
    private GameObject currentWeaponVisual;

    public event EventHandler<ShootEventArgs> OnShoot;
    public class ShootEventArgs : EventArgs
    {
        public Vector3 gunEndPointPosition;
        public Vector3 shootPosition;
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();

        if (firePoint == null)
        {
            GameObject firePointObj = new GameObject("FirePoint");
            firePointObj.transform.SetParent(transform);
            firePointObj.transform.localPosition = Vector3.right * 0.5f;
            firePoint = firePointObj.transform;
        }
    }

    private void Update()
    {
        if (mainCamera == null || aimTransform == null) return;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldMouse = mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, aimDepth));
        Vector3 aimDirection = (worldMouse - aimTransform.position).normalized;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        aimTransform.eulerAngles = new Vector3(0, 0, angle);

        if (gunSpriteRenderer != null)
        {
            gunSpriteRenderer.flipY = (angle > 90 || angle < -90);
            gunSpriteRenderer.sortingOrder = (aimTransform.position.y > transform.position.y) ? -1 : 1;
        }
    }

    public void HandleShoot(InputAction.CallbackContext context)
    {
        if (!context.performed || Time.time < nextFireTime) return;
        if (mustStopToShoot && playerMovement != null && playerMovement.IsMoving()) return;

        nextFireTime = Time.time + 1f / fireRate;

        if (isBurstFire)
            StartCoroutine(BurstFire());
        else
            ShootBullet();
    }

    private System.Collections.IEnumerator BurstFire()
    {
        for (int i = 0; i < burstCount; i++)
        {
            ShootBullet();
            yield return new WaitForSeconds(burstDelay);
        }
    }

    private void ShootBullet()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldMouse = mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, aimDepth));
        Vector2 shootDirection = (worldMouse - firePoint.position).normalized;

        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        angle += UnityEngine.Random.Range(-spreadAngle, spreadAngle);

        if (animator != null) animator.SetTrigger("Shoot");

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 finalVelocity = Quaternion.Euler(0, 0, angle) * Vector2.right * bulletSpeed;
            if (playerMovement != null) finalVelocity += playerMovement.GetVelocity() * 0.5f;
            rb.linearVelocity = finalVelocity;
        }

        float distance = Vector2.Distance(firePoint.position, worldMouse);
        float damageMultiplier = Mathf.Clamp01(1f - (distance / 15f));

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = damage * damageMultiplier;
        }

        Destroy(bullet, 3f);

        OnShoot?.Invoke(this, new ShootEventArgs
        {
            gunEndPointPosition = firePoint.position,
            shootPosition = worldMouse
        });
    }

    public void EquipWeapon(Item item)
    {
        if (item.itemType != ItemType.Weapon) return;

        bulletPrefab = item.bulletPrefabOverride != null ? item.bulletPrefabOverride : bulletPrefab;
        fireRate = item.weaponFireRate;
        damage = item.weaponDamage;
        weaponType = item.weaponType;

        if (currentWeaponVisual != null)
            Destroy(currentWeaponVisual);

        if (item.weaponVisualPrefab != null && weaponVisualHolder != null)
        {
            currentWeaponVisual = Instantiate(item.weaponVisualPrefab, weaponVisualHolder);
            currentWeaponVisual.transform.localPosition = Vector3.zero;
            currentWeaponVisual.transform.localRotation = Quaternion.identity;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthBar();
    }

    void Die()
    {
        // Trigger game over
        gameObject.SetActive(false);
    }

    private void UpdateHealthBar()
    {
        if (healthBarImage != null)
        {
            float healthPercentage = Mathf.Clamp01(currentHealth / maxHealth);
            healthBarImage.fillAmount = healthPercentage;

            if (healthPercentage > 0.6f)
                healthBarImage.color = Color.green;
            else if (healthPercentage > 0.3f)
                healthBarImage.color = Color.yellow;
            else
                healthBarImage.color = Color.red;
        }
    }


    // ✅ Tambahkan fungsi ini di sini
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
}

