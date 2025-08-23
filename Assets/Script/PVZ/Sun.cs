using UnityEngine;

public class Sun : MonoBehaviour
{
    public float dropToYPos;
    [SerializeField] private float speed = 1f;

    [Header("Spawn Settings")]
    public bool randomizeXOnSpawn = true; // default true untuk sun dari langit

    void Start()
    {
        if (randomizeXOnSpawn)
        {
            // spawn random X (sun dari langit)
            float randomX = Random.Range(-7f, 7f);
            transform.position = new Vector3(randomX, transform.position.y, 0);
        }

        // auto destroy
        Destroy(gameObject, Random.Range(6f, 12f));
    }

    void Update()
    {
        if (transform.position.y > dropToYPos)
        {
            transform.position -= new Vector3(0, speed * Time.deltaTime, 0);
        }
    }
}
