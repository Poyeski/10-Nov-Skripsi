using System.Collections;
using UnityEngine;

public class SunSpawner : MonoBehaviour
{
    public GameObject sunObject;

    private void Start()
    {
        StartCoroutine(SunSpawnerRoutine());
    }

    private IEnumerator SunSpawnerRoutine()
    {
        while (true)
        {
            if (!PauseController.IsGamePaused)
            {
                GameObject mySun = Instantiate(sunObject,
                    new Vector3(Random.Range(-8.35f, 8.35f), 5f, 0),
                    Quaternion.identity);
                mySun.GetComponent<Sun>().dropToYPos = Random.Range(2f, -3f);
            }

            float wait = Random.Range(8f, 16f);
            float timer = 0f;
            while (timer < wait)
            {
                if (!PauseController.IsGamePaused)
                    timer += Time.deltaTime;
                yield return null;
            }
        }
    }
}
