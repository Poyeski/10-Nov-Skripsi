using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAimWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform aimTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private SpriteRenderer gunSpriteRenderer; // referensi ke gun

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

    private void Update()
    {
        if (mainCamera == null || aimTransform == null) return;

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
            //Vector2 moveDir = playerMovement.MoveInput;

            //if (moveDir.y > 0.1f) // ke atas
            //    gunSpriteRenderer.sortingOrder = -1;
            //else
            //    gunSpriteRenderer.sortingOrder = 1;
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
    }



}
