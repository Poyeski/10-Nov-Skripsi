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
    private HitFlash hitFlash;

    private void Start()
    {
        health = type.health;
        speed = type.speed;
        damage = type.damage;
        range = type.range;
        eatCooldown = type.eatCooldown;

        sr = GetComponent<SpriteRenderer>();
        sr.sprite = type.sprite;
        originalColor = sr.color;

        hitFlash = GetComponent<HitFlash>();

        if (enableDebug)
            Debug.Log($"[Zombie] Spawned: {gameObject.name} | HP: {health}, DMG: {damage}, SPD: {speed}");
    }

    private void Update()
    {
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
        if (!canEat || !targetPlant) return;

        canEat = false;
        Invoke("ResetEatCooldown", eatCooldown);

        targetPlant.Hit(damage);

        if (enableDebug)
            Debug.Log($"[Zombie] {gameObject.name} attacked {targetPlant.name} for {damage} damage");
    }

    void ResetEatCooldown() => canEat = true;

    private void FixedUpdate()
    {
        if (!targetPlant)
        {
            transform.position -= new Vector3(speed * Time.fixedDeltaTime, 0, 0);
        }
    }

    public void Hit(int damage)
    {
        health -= damage;

        if (hitFlash != null) hitFlash.Flash();

        if (enableDebug)
            Debug.Log($"[Zombie] {gameObject.name} took {damage} damage, HP left: {health}");

        if (health <= 0)
        {
            if (enableDebug)
                Debug.Log($"[Zombie] {gameObject.name} died");
            Destroy(gameObject);
        }
    }
}
