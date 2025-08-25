using PVZ;
using UnityEngine;

public class Zombie : MonoBehaviour
{
    private float speed;
    private int health;
    private int damage;
    private float range;

    public ZombieType type;
    public LayerMask plantMask;

    private float eatCooldown;
    private bool canEat = true;
    public Plant targetPlant;

    [Header("Debug Settings")]
    public bool enableDebug = true;

    private SpriteRenderer sr;
    private Color originalColor;
    private HitFlashHybrid hitFlash;

    private bool isFrozen;   // dipakai beneran

    public bool IsFrozen => isFrozen; // <- properti publik biar bisa dibaca script lain

    private AudioSource source;
    public AudioClip[] groans;

    public bool LastZombie;

    public bool dead;

    private WaveManager waveManager;

    private float groanTimer;

    private void Start()
    {
        waveManager = FindObjectOfType<WaveManager>();

        health = type.health;
        speed = type.speed;
        damage = type.damage;
        range = type.range;
        eatCooldown = type.eatCooldown;

        sr = GetComponent<SpriteRenderer>();
        sr.sprite = type.sprite;
        originalColor = sr.color;

        hitFlash = GetComponent<HitFlashHybrid>();

        // aktifkan ZombieShooter kalau bisa nembak
        ZombieShooter zs = GetComponent<ZombieShooter>();
        if (zs != null)
        {
            zs.type = type;
            zs.enabled = type.canShoot;
        }

        source = GetComponent<AudioSource>();
        Invoke("Groan", Random.Range(1f, 20f));
    }


    void Groan()
    {
        source.PlayOneShot(groans[Random.Range(0, groans.Length)]);
    }

    private void Update()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan update saat pause

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.left, range, plantMask);

        if (hit.collider)
        {
            targetPlant = hit.collider.GetComponent<Plant>();
            Eat();
        }

        if (health == 1)
        {
            sr.sprite = type.deathSprite;
            if (enableDebug)
                Debug.Log($"[Zombie] {gameObject.name} is at death state (HP=1)");
        }
    }

    void Eat()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan makan saat pause
        if (!canEat || !targetPlant) return;

        canEat = false;
        Invoke(nameof(ResetEatCooldown), eatCooldown);

        targetPlant.Hit(damage);

        if (enableDebug)
            Debug.Log($"[Zombie] {gameObject.name} attacked {targetPlant.name} for {damage} damage");
    }

    void ResetEatCooldown() => canEat = true;

    private void FixedUpdate()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan movement saat pause

        if (!targetPlant)
        {
            transform.position -= new Vector3(speed * Time.fixedDeltaTime, 0, 0);
        }
    }

    public void Hit(int damage, bool freeze)
    {
        source.PlayOneShot(type.hitClips[Random.Range(0, type.hitClips.Length)]);
        
        health -= damage;

        if (freeze)
        {
            Freeze();
        }

        if (hitFlash != null) hitFlash.Flash();

        if (enableDebug)
            Debug.Log($"[Zombie] {gameObject.name} took {damage} damage, HP left: {health}");

        if (health <= 0)
        {
            waveManager?.OnZombieKilled();
            // Panggil WaveManager
            WaveManager wm = FindObjectOfType<WaveManager>();
            if (wm != null) wm.OnZombieKilled();

            if (LastZombie)
                GameObject.Find("PVZGameManager").GetComponent<GameManager>().Win();
            dead = true;

            if (enableDebug)
                Debug.Log($"[Zombie] {gameObject.name} died");
            Destroy(gameObject);
        }
    }

    void Freeze()
    {
        CancelInvoke(nameof(UnFreeze));
        sr.color = Color.blue;
        speed = type.speed / 2;
        isFrozen = true;
        Invoke(nameof(UnFreeze), 5);

        if (enableDebug)
            Debug.Log($"[Zombie] {gameObject.name} frozen for 5s");
    }

    void UnFreeze()
    {
        sr.color = originalColor;
        speed = type.speed;
        isFrozen = false;

        if (enableDebug)
            Debug.Log($"[Zombie] {gameObject.name} unfrozen");
    }
}
