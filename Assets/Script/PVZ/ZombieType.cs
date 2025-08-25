using UnityEngine;

[CreateAssetMenu(fileName = "New ZombieType", menuName = "Zombie")]
public class ZombieType : ScriptableObject
{
    [Header("Prefab & Visual")]
    public GameObject prefab;
    public Sprite sprite;
    public Sprite deathSprite;

    [Header("Stats Dasar")]
    public int health;
    public float speed;
    public int damage;
    public float range = 0.5f;
    public float eatCooldown = 1f;

    [Header("Audio")]
    public AudioClip[] hitClips;

    [Header("Shooter Settings")]
    public bool canShoot;
    public GameObject bulletPrefab;
    public float shootRange = 6f;
    public float shootCooldown = 1.5f;
    public int shootDamage = 10;
}

