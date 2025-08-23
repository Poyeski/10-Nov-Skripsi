using UnityEngine;

public class SunFlower : MonoBehaviour
{
    public GameObject sunObject;
    public float cooldown;

    private void Start()
    {
        InvokeRepeating("SpawnSun", cooldown, cooldown);
    }

    //void SpawnSun()
    //{
    //    GameObject mySun = Instantiate(sunObject, new Vector3(transform.position.x + Random.Range(-0.5f, 0.5f), transform.position.y + Random.Range(0f, 0.5f), 0), Quaternion.identity);
    //    mySun.GetComponent<Sun>().dropToYPos = transform.position.y - 1;
    //}

    void SpawnSun()
    {
        GameObject mySun = Instantiate(
            sunObject,
            new Vector3(transform.position.x + Random.Range(-0.5f, 0.5f),
                        transform.position.y + Random.Range(0f, 0.5f),
                        0),
            Quaternion.identity
        );

        Sun sunScript = mySun.GetComponent<Sun>();
        if (sunScript != null)
        {
            sunScript.randomizeXOnSpawn = false; // supaya ga random ulang
            sunScript.dropToYPos = transform.position.y - 1;
        }
    }




}
