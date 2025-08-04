using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();

    // Update is called once per frame
    void Update() => transform.right = rb.linearVelocity;

    
    
}