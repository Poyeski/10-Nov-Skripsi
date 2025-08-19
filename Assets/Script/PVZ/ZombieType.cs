using UnityEngine;


[CreateAssetMenu(fileName ="New ZombieType", menuName ="Zombie")]
public class ZombieType : ScriptableObject
{
    public int health;
    public float speed;

    public int damage;
    public float range = 0.5f;
    public float eatCooldown = 1f;

    public AudioClip[] hitClips;

    public Sprite sprite;
    public Sprite deathSprite;


}
