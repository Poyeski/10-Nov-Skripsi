using UnityEngine;
using UnityEngine.InputSystem;

public class GunController : MonoBehaviour
{
    [SerializeField] private Animator gunAnim;
    [SerializeField] private Transform gun;
    [SerializeField] private Camera mainCamera;

    void Update()
    {
        if (gun == null || mainCamera == null) return;

        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mousePos.z = gun.position.z;

        Vector3 direction = mousePos - gun.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        gun.rotation = Quaternion.Euler(0f, 0f, angle);

        if (direction.x < 0)
            gun.localScale = new Vector3(1, -1, 1);
        else
            gun.localScale = new Vector3(1, 1, 1);

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (gunAnim != null)
            gunAnim.SetTrigger("Shoot");
    }
}
