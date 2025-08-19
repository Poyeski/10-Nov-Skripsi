using UnityEngine;

public class BulletPVZ : MonoBehaviour
{
    public int damage;
    public float speed = 0.1f;

    public bool freeze;

    //private void Update()
    //{
    //    transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
    //}

    private Vector2 direction = Vector2.right;
    public float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }



    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    private void Update()
    {
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Zombie>(out Zombie zombie))
        {
            zombie.Hit(damage, freeze);
            Destroy(gameObject); // langsung destroy
        }
    }




}
