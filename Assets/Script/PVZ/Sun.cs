using System.Collections;
using UnityEngine;

public class Sun : MonoBehaviour
{
    public float dropToYPos;
    [SerializeField] private float speed = 1f;

    [Header("Spawn Settings")]
    public bool randomizeXOnSpawn = true; // default true untuk sun dari langit

    private Coroutine destroyRoutine;

    void Start()
    {
        destroyRoutine = StartCoroutine(AutoDestroy());

        if (randomizeXOnSpawn)
        {
            // spawn random X (sun dari langit)
            float randomX = Random.Range(-7f, 7f);
            transform.position = new Vector3(randomX, transform.position.y, 0);
        }

        // auto destroy
        //Destroy(gameObject, Random.Range(6f, 12f));
    }

    void Update()
    {
        if (PauseController.IsGamePaused) return; // hentikan jatuh saat pause

        if (transform.position.y > dropToYPos)
        {
            transform.position -= new Vector3(0, speed * Time.deltaTime, 0);
        }
    }


    IEnumerator AutoDestroy()
    {
        float lifetime = Random.Range(6f, 12f);
        float timer = 0f;

        while (timer < lifetime)
        {
            if (!PauseController.IsGamePaused)
                timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }


}
