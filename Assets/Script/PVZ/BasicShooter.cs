using UnityEngine;

public class BasicShooter : MonoBehaviour
{
    public GameObject bullet;
    public Transform shootOrigin;

    public float cooldown = 1f;
    private float cooldownTimer;

    private bool canShoot;

    public float range;
    public LayerMask shootMask;

    private GameObject target;


    private AudioSource source;
    public AudioClip[] shootClips;

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        //Invoke("ResetCooldown", cooldown);
        canShoot = true;
    }

    //private void Update()
    //{
    //    //RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right, range, shootMask);
    //    RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, range, shootMask);
    //    Debug.DrawRay(transform.position, transform.right * range, Color.green);


    //    if (hit.collider)
    //    {
    //        target = hit.collider.gameObject;

    //        Shoot();
    //    }
    //    Debug.DrawRay(transform.position, Vector2.right * range, Color.green);

    //}

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, range, shootMask);
        Debug.DrawRay(transform.position, transform.right * range, Color.green);

        if (hit.collider)
        {
            target = hit.collider.gameObject;
            Shoot();
        }
    }

    void Shoot()
    {
        if (cooldownTimer > 0) return;

        cooldownTimer = cooldown; // reset timer

        source.PlayOneShot(shootClips[Random.Range(0, shootClips.Length)]);

        GameObject myBullet = Instantiate(bullet, shootOrigin.position, Quaternion.identity);
        myBullet.GetComponent<BulletPVZ>().SetDirection(Vector2.left, true);
    }

    //private void ResetCooldown()
    //{
    //    canShoot = true;
    //}



    //void Shoot()
    //{
    //    if (!canShoot)
    //        return;

    //    canShoot = false;
    //    Invoke("ResetCooldown", cooldown);

    //    GameObject myBullet = Instantiate(bullet, shootOrigin.position, Quaternion.identity);

    //    // kasih arah ke script BulletPVZ
    //    myBullet.GetComponent<BulletPVZ>().SetDirection(Vector2.right);
    //}


}
