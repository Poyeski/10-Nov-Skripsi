using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEditor.SearchService;

public class GameManager : MonoBehaviour
{
    [Header("Plant Placement")]
    public GameObject currentPlant;
    public Sprite currentPlantSprite;
    public Transform tiles;
    public LayerMask tileMask;

    [Header("Sun System")]
    public LayerMask sunMask;          // Layer khusus Sun
    public int sun;
    public TextMeshProUGUI sunText;
    public AudioClip sunClip;
    public AudioSource sunSource;

    [Header("Audio")]
    public AudioClip plantSFX;
    private AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();
        if (sunSource == null)
            sunSource = gameObject.AddComponent<AudioSource>();
    }

    public void Win()
    {
        if (SceneManager.GetActiveScene().buildIndex + 1 > SceneManager.sceneCountInBuildSettings - 1)
        {
            SceneManager.LoadScene(0);
            return; 
        } else
        {
            PlayerPrefs.SetInt("levelSave", SceneManager.GetActiveScene().buildIndex + 1);
        }
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    void Update()
    {
        // Update UI Sun
        sunText.text = sun.ToString();

        // --- Plant Placement ---
        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hitTile = Physics2D.Raycast(mouseWorld, Vector2.zero, Mathf.Infinity, tileMask);

        // Reset semua tile preview
        foreach (Transform tile in tiles)
            tile.GetComponent<SpriteRenderer>().enabled = false;

        if (hitTile.collider && currentPlant && !hitTile.collider.GetComponent<Tile>().hasPlant)
        {
            hitTile.collider.GetComponent<SpriteRenderer>().sprite = currentPlantSprite;
            hitTile.collider.GetComponent<SpriteRenderer>().enabled = true;

            if (Input.GetMouseButtonDown(0))
            {
                Plant(hitTile.collider.gameObject);
            }
        }

        // --- Sun Collect ---
        if (Input.GetMouseButtonDown(0))
        {
            // Cek apakah mouse klik Sun
            Collider2D hitSun = Physics2D.OverlapPoint(mouseWorld, sunMask);
            if (hitSun != null)
            {
                sun += 25;  // Tambah sun
                if (sunSource != null && sunClip != null)
                {
                    sunSource.pitch = Random.Range(0.95f, 1.1f);
                    sunSource.PlayOneShot(sunClip);
                }
                Destroy(hitSun.gameObject);
                Debug.Log("Sun collected! Total sun: " + sun);
            }
        }
    }

    void Plant(GameObject tileObj)
    {
        if (currentPlant == null) return;

        GameObject plantObj = Instantiate(currentPlant, tileObj.transform.position, Quaternion.identity);

        Tile tile = tileObj.GetComponent<Tile>();
        tile.hasPlant = true;
        tile.plantedObject = plantObj;                     // simpan reference ke plantedObject

        Plant plantScript = plantObj.GetComponent<Plant>();
        if (plantScript != null)
            plantScript.parentTile = tile;                // kasih tahu plant tile mana tempatnya

        if (source != null && plantSFX != null)
            source.PlayOneShot(plantSFX);

        currentPlant = null;
        currentPlantSprite = null;
    }


    // Optional: untuk membeli plant
    public void BuyPlant(GameObject plant, Sprite sprite)
    {
        currentPlant = plant;
        currentPlantSprite = sprite;
    }
}
