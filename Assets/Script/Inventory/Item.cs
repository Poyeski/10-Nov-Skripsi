using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine.EventSystems;

public enum WeaponType
{
    Pistol,
    SMG,
    LMG,
    Sniper,
    AssaultRifle,
    BoltAction
}

public enum ItemType
{
    Consumable,
    Weapon
}

public class Item : MonoBehaviour, IPointerClickHandler
{
    [Header("General Info")]
    public int ID;                         // ✅ Unique identifier
    public string Name;
    public int quantity = 1;
    public string Description;
    public Sprite Icon;

    public ItemType itemType;              // ✅ Sudah DIPINDAH ke dalam class

    private TMP_Text quantityText;

    [Header("Visual Prefab (optional)")]
    public GameObject weaponVisualPrefab;

    [Header("Weapon Data (only if itemType == Weapon)")]
    public WeaponType weaponType;
    public float weaponDamage = 10f;
    public float weaponFireRate = 1f;
    public GameObject bulletPrefabOverride;

    private void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        UpdateQuantityDisplay();
    }

    public void AddToStack(int amount = 1)
    {
        quantity += amount;
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity -= removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }

    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
        {
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
        }
    }

    public virtual void UseItem()
    {
        Debug.Log("Using item: " + Name);
    }

    public virtual void ShowPopUp()
    {
        Sprite itemIcon = GetComponent<Image>()?.sprite;

        if (ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (UIInventoryDescription.Instance != null)
        {
            UIInventoryDescription.Instance.SetDescription(
                Icon != null ? Icon : GetComponent<Image>()?.sprite,
                Name,
                Description
            );
        }
    }
}
