using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public Animator ani;

    private bool hasLost;

    public AudioClip loseMusic;
    public AudioClip scream;
    public AudioSource music;

    private AudioSource source;


    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //layer = cari yang namanya
        if (other.gameObject.layer == 9)
        {
            if(hasLost || other.GetComponent<Zombie>().dead)
            {
                return;
            }

            hasLost = true;

            source.PlayOneShot(loseMusic);
            source.PlayOneShot(scream);
            music.Stop();

            ani.Play("deathAnim");
            Invoke("RestartScene", 5);
        }
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
