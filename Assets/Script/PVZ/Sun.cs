using UnityEngine;

public class Sun : MonoBehaviour
{
    public float dropToYPos;
    [SerializeField] private float speed = 1f;

    void Start()
    {
        // spawn random X
        float randomX = Random.Range(-7f, 7f);
        transform.position = new Vector3(randomX, transform.position.y, 0);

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
