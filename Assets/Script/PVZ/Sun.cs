using UnityEngine;

public class Sun : MonoBehaviour
{
    public float dropToYPos;
    [SerializeField] private float speed = 1f; // bisa diatur dari Inspector

    void Start()
    {
       

        // Hancur otomatis setelah 6-12 detik kalau tidak diklik
        Destroy(gameObject, Random.Range(6f, 12f));
    }

    void Update()
    {
        // Turunkan sampai batas Y
        if (transform.position.y > dropToYPos)
        {
            transform.position -= new Vector3(0, speed * Time.deltaTime, 0);
        }

        //// Cek klik mouse
        //if (Input.GetMouseButtonDown(0))
        //{
        //    // Ambil posisi mouse → world position
        //    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        //    // Raycast dari posisi mouse
        //    RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        //    // Kalau raycast kena objek ini → destroy
        //    if (hit.collider != null && hit.collider.gameObject == gameObject)
        //    {
        //        Destroy(gameObject);
        //    }
        //}
        
    }
    void OnMouseDown()
    {
        Debug.Log("Sun diklik!");
        Destroy(gameObject); // klik langsung hancur
    }
}
