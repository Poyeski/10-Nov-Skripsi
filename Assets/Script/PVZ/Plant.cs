using UnityEngine;

public class Plant : MonoBehaviour
{
    public int health;

    private void Start()
    {
        // Set layer ke "Plant" (pastikan layer "Plant" sudah dibuat di Unity Inspector > Layers)
        gameObject.layer = LayerMask.NameToLayer("Plant");
    }

    public void Hit(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}

