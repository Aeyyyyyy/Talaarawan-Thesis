using UnityEngine;

[System.Serializable]
public class InventorySlotSaveData
{
    public string itemID;
    public int amount;
    public float durability;

    public InventorySlotSaveData(string itemID, int amount, float durability)
    {
        this.itemID = itemID;
        this.amount = amount;
        this.durability = durability;
    }
}
