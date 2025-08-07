using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Item;

public class PlayerAimWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform aimTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private SpriteRenderer gunSpriteRenderer; // referensi ke gun

    [Header("Health")]
    public float maxHealth = 100f;
    public Image healthBarImage;
    private float currentHealth;

    [Header("Settings")]
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float aimDepth = 10f;

    [Header("Movement Input (from PlayerMovement.cs)")]
    [SerializeField] private PlayerMovement playerMovement; // drag referensi dari inspector

    public event EventHandler<ShootEventArgs> OnShoot;


    [Serializable]
    public class ShootEventArgs : EventArgs
    {
        public Vector3 gunEndPointPosition;
        public Vector3 shootPosition;
    }

    public float CurrentHealth => currentHealth; // Properti publik untuk currentHealth
    public float MaxHealth => maxHealth; // Properti publik untuk maxHealth

    // Code Baru Untuk Weapon Item
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private float damage = 10f;
    private float nextFireTime = 0f;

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

        // --- Tes HP ---
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Debug.Log("Mengurangi HP 10");
            TakeDamage(10f); // tekan H untuk self damage 10
        }

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            Debug.Log("Menyembuhkan HP 10");
            Heal(10f); // tekan J untuk heal 10
        }


        // --- Aiming ---
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldMouse = mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, aimDepth));
        Vector3 aimDirection = (worldMouse - aimTransform.position).normalized;

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        aimTransform.eulerAngles = new Vector3(0, 0, angle);

        // --- Flip Gun ---
        if (gunSpriteRenderer != null)
        {
            gunSpriteRenderer.flipY = (angle > 90 || angle < -90);
        }

        // --- Sorting Order (layer depan/belakang berdasarkan arah vertikal) ---
        if (playerMovement != null)
        {
           
            if (aimTransform.position.y > transform.position.y)
                gunSpriteRenderer.sortingOrder = -1; // di belakang
            else
                gunSpriteRenderer.sortingOrder = 1; // di depan

        }
    }

    // Input System callback dari PlayerInput
    public void HandleShoot(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        // Code Baru Untuk Weapon Item
        if (Time.time < nextFireTime) return; // Tambahan: cek cooldown

        nextFireTime = Time.time + 1f / fireRate; // Tambahan: delay berdasarkan fireRate
        //---------------------------------

        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldMouse = mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, aimDepth));

        Vector2 shootDirection = (worldMouse - firePoint.position).normalized; // Ubah jadi Vector2

        if (animator != null)
            animator.SetTrigger("Shoot");

        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.Euler(0, 0, angle);

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 playerVelocity = playerMovement != null ? playerMovement.GetVelocity() : Vector2.zero;
            Vector2 finalVelocity = shootDirection * bulletSpeed + playerVelocity * 0.5f; // momentum sebagian
            rb.linearVelocity = finalVelocity;
        }

        Destroy(bullet, 3f);

        OnShoot?.Invoke(this, new ShootEventArgs
        {
            gunEndPointPosition = firePoint.position,
            shootPosition = worldMouse
        });

        // Code Baru Untuk Weapon Item
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = damage;
        }

    }
    void UpdateHealthBar()
    {
        if (healthBarImage != null)
        {
            float healthPercentage = Mathf.Clamp01(currentHealth / maxHealth);
            healthBarImage.fillAmount = healthPercentage;

            // Change color based on health
            if (healthPercentage > 0.6f)
                healthBarImage.color = Color.green;
            else if (healthPercentage > 0.3f)
                healthBarImage.color = Color.yellow;
            else
                healthBarImage.color = Color.red;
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

        //GameController gm = Object.FindAnyObjectByType<GameController>();
        //if (gm != null)
        //{
        //    gm.GameOver();
        //}

        // Disable player
        gameObject.SetActive(false);
    }

    // Code Baru Untuk Weapon Item
    public void EquipWeapon(Item item)
    {
        if (item.itemType != ItemType.Weapon) return;

        // Ganti data senjata
        bulletPrefab = item.bulletPrefabOverride != null ? item.bulletPrefabOverride : bulletPrefab;
        bulletSpeed = 20f; // Default bisa kamu atur lebih detail
        fireRate = item.weaponFireRate;
        damage = item.weaponDamage;

        // Ganti model gun (opsional) jika kamu ingin tampilan senjata berbeda
        // TODO: instantiate gun model prefab here if needed
    }



}
