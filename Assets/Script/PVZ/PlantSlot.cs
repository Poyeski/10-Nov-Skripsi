using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlantSlot : MonoBehaviour
{
    public Sprite plantSprite;

    public GameObject plantObject;

    public Image icon;

    public TextMeshProUGUI priceText;

    public int price;

    private GameManager gms;

    private void Start()
    {
        gms = GameObject.Find("PVZGameManager").GetComponent<GameManager>();
        GetComponent<Button>().onClick.AddListener(BuyPlant);
    }

    //private void BuyPlant()
    //{
    //    //if (gms.sun >= price && !gms.currentPlant)
    //    //{
    //    //    gms.sun -= price;
    //    //    gms.BuyPlant(plantObject, plantSprite);
    //    //}
    //    if (gms.sun >= price)
    //    {
    //        gms.sun -= price;
    //        gms.BuyPlant(plantObject, plantSprite);
    //    }

    //}
    private void BuyPlant()
    {
        // Cek apakah kita sudah pilih plant yang sama
        if (gms.currentPlant == plantObject) return;

        // Kalau beda, set plant baru, TANPA potong sun
        gms.BuyPlant(plantObject, plantSprite, price);
    }



    private void OnValidate()
    {
        if (plantSprite)
        {
            icon.enabled = true;
            icon.sprite = plantSprite;
            priceText.text = price.ToString(); 
        }
        else
        {
            icon.enabled = false;
        }
    }
    
}
