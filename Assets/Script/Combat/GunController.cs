using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
    [SerializeField] private Animator gunAnim;
    [SerializeField] private Transform gun;
    [SerializeField] private Camera mainCamera;

    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed;

    void Update()
    {
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3 direction = mousePos - gun.position;
        direction.z = 0f;

        gun.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        if (direction.x < 0)
            gun.localScale = new Vector3(1, -1, 1);
        else
            gun.localScale = new Vector3(1, 1, 1);
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector3 direction = mousePos - gun.position;
            direction.z = 0f;

            Shoot(direction);
            Debug.Log("Shot!");
            gunAnim.SetTrigger("Shoot");
        }
    }

    public void Shoot(Vector3 direction)
    {
        GameObject newBullet = Instantiate(bulletPrefab, gun.position, Quaternion.identity);
        newBullet.GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * bulletSpeed;
    }
}

