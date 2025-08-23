using UnityEngine;

[CreateAssetMenu(fileName = "New ZombieType", menuName = "Zombie")]
public class ZombieType : ScriptableObject
{
    [Header("Stats Dasar")]
    public int health;
    public float speed;
    public int damage; // untuk gigitan
    public float range = 0.5f;
    public float eatCooldown = 1f;

    [Header("Audio & Visual")]
    public AudioClip[] hitClips;
    public Sprite sprite;
    public Sprite deathSprite;

    [Header("Shooter Settings")]
    public bool canShoot;                 // toggle: zombie bisa nembak atau tidak
    public GameObject bulletPrefab;       // prefab peluru
    public float shootRange = 6f;         // jangkauan tembak
    public float shootCooldown = 1.5f;    // delay antar tembakan
    public int shootDamage = 10;          // damage peluru
}
