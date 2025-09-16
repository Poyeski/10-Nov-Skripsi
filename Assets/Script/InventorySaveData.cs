using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class InventorySaveData
{
   public int itemID; // Unique identifier for the item
   public int slotIndex; // Index of the slot in the inventory where the item is stored
   // -|  revisi 1 - buat benerin teleporter item gk bisa.
   //  v
   //public List<InventorySaveData> inventorySaveData; // List to hold inventory save data for multiple items
   //--------------------------------------------------
   public int quantity = 1; // Quantity of the item in the inventory slot

}
