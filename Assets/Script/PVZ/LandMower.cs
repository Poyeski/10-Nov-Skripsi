using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEngine;

public class LandMower : MonoBehaviour
{
    public bool isMoving;

    public float speed = 1f;

    public AudioClip sound;
    private AudioSource source;

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == 9) // pastikan ini zombie
        {
            if (!isMoving)
            {
                source.PlayOneShot(sound);
            }

            if (isMoving) return;

            // Aktifkan mower dulu
            isMoving = true;
            Destroy(gameObject, 8);

            // Baru kasih damage ke zombie
            Zombie z = other.GetComponent<Zombie>();
            if (z != null)
            {
                z.Hit(100, false);
            }
        }
    }


    private void Update()
    {
        if (PauseController.IsGamePaused) return; // <<< hentikan gerak saat pause

        if (isMoving)
        {
            transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
        }
    }

}
