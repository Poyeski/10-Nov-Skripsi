using System.Collections;
using UnityEngine;

public class SunFlower : MonoBehaviour
{
    public GameObject sunObject;
    public float cooldown;

    private void Start()
    {
        StartCoroutine(SunFlowerRoutine());
    }

    private IEnumerator SunFlowerRoutine()
    {
        float timer = 0f;

        while (true)
        {
            if (!PauseController.IsGamePaused)
                timer += Time.deltaTime;

            if (timer >= cooldown)
            {
                SpawnSun();
                timer = 0f;
            }

            yield return null;
        }
    }


    private void SpawnSun()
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
            sunScript.randomizeXOnSpawn = false;
            sunScript.dropToYPos = transform.position.y - 1;
        }
    }
}
