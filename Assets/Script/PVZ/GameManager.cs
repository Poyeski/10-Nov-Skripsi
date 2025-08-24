using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEditor.SearchService;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Plant Placement")]
    public GameObject currentPlant;
    public Sprite currentPlantSprite;
    public int currentPlantPrice;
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
    public AudioClip shovelSFX;   // <<< tambahin ini
    private AudioSource source;

    [Header("Shovel System")]
    public bool shovelMode = false;
    public Image shovelPanelUI;   // assign ke ShovelPanel
    public Image cursorShovelUI;  // assign ke Image (sprite Shovel)
    private Tile hoveredTile;

    public float refundRate = 0.5f; // 50% dari harga


    void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();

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
        HandleShovelMode();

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

        if (shovelMode)
        {
            if (hitTile.collider)
            {
                Tile tile = hitTile.collider.GetComponent<Tile>();
                if (tile != null && tile.hasPlant && tile.plantedObject != null)
                {
                    // tampilkan shovel cursor di atas plant
                    cursorShovelUI.gameObject.SetActive(true);
                    Vector3 worldPos = tile.transform.position;
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
                    cursorShovelUI.transform.position = screenPos + new Vector3(0, 30f, 0); // offset dikit ke atas
                }
                else
                {
                    cursorShovelUI.gameObject.SetActive(false);
                }
            }
            else
            {
                cursorShovelUI.gameObject.SetActive(false);
            }
            if (Input.GetMouseButtonDown(0) && hitTile.collider)
            {
                Tile tile = hitTile.collider.GetComponent<Tile>();
                if (tile != null && tile.hasPlant && tile.plantedObject != null)
                {
                    Destroy(tile.plantedObject);
                    tile.hasPlant = false;
                    tile.plantedObject = null;

                    cursorShovelUI.gameObject.SetActive(false); // hilangkan shovel cursor
                    UnselectShovel(); // otomatis batal setelah remove
                }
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
        // Kalau klik kanan, cancel selection
        if (Input.GetMouseButtonDown(1)) // 1 = klik kanan
        {
            CancelPlantSelection();
        }

        // --- SHOVEL --- //
        if (Input.GetMouseButtonDown(1) && shovelMode) // klik kanan untuk unselect
        {
            UnselectShovel();
        }

    }

    void Plant(GameObject tileObj)
    {
        if (currentPlant == null) return;

        // Cek cukup sun sebelum tanam
        if (sun < currentPlantPrice) return;

        // Spawn tanaman
        GameObject plantObj = Instantiate(currentPlant, tileObj.transform.position, Quaternion.identity);

        Tile tile = tileObj.GetComponent<Tile>();
        tile.hasPlant = true;
        tile.plantedObject = plantObj;

        Plant plantScript = plantObj.GetComponent<Plant>();
        if (plantScript != null)
            plantScript.parentTile = tile;

        // --- POTONG SUN DI SINI ---
        sun -= currentPlantPrice;

        if (source != null && plantSFX != null)
            source.PlayOneShot(plantSFX);

        // Reset selection setelah tanam
        currentPlant = null;
        currentPlantSprite = null;
        currentPlantPrice = 0;

       
    }



    // Optional: untuk membeli plant
    public void BuyPlant(GameObject plant, Sprite sprite, int price)
    {
        currentPlant = plant;
        currentPlantSprite = sprite;
        currentPlantPrice = price;
    }

    public void CancelPlantSelection()
    {
        currentPlant = null;
        currentPlantSprite = null;
        currentPlantPrice = 0;
    }

    public void SelectShovel()
    {
        shovelMode = true;
        cursorShovelUI.gameObject.SetActive(false); // belum ada hover
        Debug.Log("Shovel Selected");
    }

    public void UnselectShovel()
    {
        shovelMode = false;
        cursorShovelUI.gameObject.SetActive(false); // hilangkan cursor shovel
        Debug.Log("Shovel Unselected");
    }

    void HandleShovelMode()
    {
        if (!shovelMode) return;

        // batal dengan klik kanan
        if (Input.GetMouseButtonDown(1))
        {
            UnselectShovel();
            return;
        }

        // raycast ke tile
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null)
        {
            Tile tile = hit.collider.GetComponent<Tile>();

            if (tile != null && tile.hasPlant && tile.plantedObject != null)
            {
                hoveredTile = tile;

                // tampilkan shovel cursor di atas tile
                cursorShovelUI.gameObject.SetActive(true);
                Vector3 worldPos = tile.transform.position;
                Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
                cursorShovelUI.transform.position = screenPos + new Vector3(0, 30f, 0); // offset biar pas di atas plant

                // klik kiri → remove plant
                if (Input.GetMouseButtonDown(0))
                {
                    Destroy(tile.plantedObject);
                    tile.hasPlant = false;
                    tile.plantedObject = null;

                    if (source != null && shovelSFX != null)
                        source.PlayOneShot(shovelSFX);  // <<< mainkan suara shovel


                    cursorShovelUI.gameObject.SetActive(false);
                    UnselectShovel(); // shovel hilang setelah pakai
                }
            }
            else
            {
                cursorShovelUI.gameObject.SetActive(false);
                hoveredTile = null;
            }
        }
        else
        {
            cursorShovelUI.gameObject.SetActive(false);
            hoveredTile = null;
        }
    }
}

