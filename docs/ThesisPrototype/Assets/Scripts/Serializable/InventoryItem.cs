using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    [SerializeField]private string itemID;
    [SerializeField]private int amount;
    public float durability;

    public string getItemID => itemID;
    public int getAmount => amount;
    public InventoryItem(string id, int qty, float dur)
    {
        itemID = id;
        amount = qty;
        durability = dur;
    }
    public int addToStack(int amountToAdd, int maxStack)
    {
        int spaceLeft = maxStack - amount;
        int amountAdded = Mathf.Min(amountToAdd, spaceLeft);

        amount += amountAdded;

        return amountToAdd - amountAdded;
    }
    public int removeFromStack(int amountToRemove)
    {
        int amountRemoved = Mathf.Min(amountToRemove, amount);
        amount -= amountRemoved;
        return amountToRemove - amountRemoved;
    }
    public int setAmount(int newAmount)
    {
        amount = newAmount;
        return amount;
    }
}
