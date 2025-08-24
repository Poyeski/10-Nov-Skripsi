using UnityEngine;

public class BulletPVZ : MonoBehaviour
{
    public int damage = 10;
    public float speed = 5f;
    public bool isZombieBullet = false;
    private Vector2 direction = Vector2.right; // default ke kanan (tanaman)

    private void Update()
    {
        if (PauseController.IsGamePaused) return; // Stop peluru saat pause
        transform.Translate(direction * speed * Time.deltaTime);
    }


    public void SetDirection(Vector2 dir, bool zombieBullet)
    {
        direction = dir.normalized; // pastikan normalisasi
        isZombieBullet = zombieBullet;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isZombieBullet && collision.CompareTag("Plant"))
        {
            Plant p = collision.GetComponent<Plant>();
            if (p != null) p.Hit(damage);
            Destroy(gameObject);
        }
        else if (!isZombieBullet && collision.CompareTag("Zombie"))
        {
            Zombie z = collision.GetComponent<Zombie>();
            if (z != null) z.Hit(damage, freeze: false);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("BulletBlocker"))
        {
            Destroy(gameObject);
        }
    }
}
