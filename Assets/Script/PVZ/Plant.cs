using UnityEngine;

public class Plant : MonoBehaviour
{
    public int health;

    public Tile parentTile;

    [Header("Debug Settings")]
    public bool enableDebug = false;

    private HitFlash hitFlash;

    public PlantSlot slot; 

    private void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("Plant");
        hitFlash = GetComponent<HitFlash>();

        if (enableDebug)
            Debug.Log($"[Plant] {gameObject.name} spawned with HP: {health}");
    }

    public void Hit(int damage)
    {
        health -= damage;

        if (hitFlash != null) hitFlash.TriggerFlash();

        if (enableDebug)
            Debug.Log($"[Plant] {gameObject.name} took {damage} damage, HP left: {health}");

        if (health <= 0)
        {
            if (enableDebug)
                Debug.Log($"[Plant] {gameObject.name} destroyed!");
            Destroy(gameObject);
        }
    }
    private void OnDestroy()
    {
        if (parentTile != null)
        {
            parentTile.hasPlant = false;
            parentTile.plantedObject = null; // reset reference agar tile benar-benar kosong
        }
    }

}
