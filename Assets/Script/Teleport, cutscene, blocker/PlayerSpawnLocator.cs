using UnityEngine;
using System.Collections;

[DefaultExecutionOrder(200)]
public class PlayerSpawnLocator : MonoBehaviour
{
    public string playerTag = "Player";

    private void Start() { StartCoroutine(SpawnRoutine()); }

    private IEnumerator SpawnRoutine()
    {
        // Pastikan komponen lain (SaveController dsb.) sudah init
        yield return null; yield return null;

        if (string.IsNullOrEmpty(TravelContext.TargetSpawnId)) yield break;

        var player = GameObject.FindGameObjectWithTag(playerTag);
        if (!player) yield break;

        var points = FindObjectsOfType<SpawnPoint>(true);
        foreach (var sp in points)
        {
            if (sp && sp.id == TravelContext.TargetSpawnId)
            {
                player.transform.position = sp.transform.position;
                break;
            }
        }

        // habis pakai, kosongkan
        TravelContext.TargetSpawnId = null;
        TravelContext.UseSpawnOverride = false;
    }
}

