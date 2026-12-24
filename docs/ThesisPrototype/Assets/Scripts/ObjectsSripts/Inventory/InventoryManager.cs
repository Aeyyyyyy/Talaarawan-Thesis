using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [System.NonSerialized]public List<InventoryItem> inventoryData = new List<InventoryItem>();//System.NonSerialized is a must because unity automatically fills the inventoryData instead of leaving it null

    private Dictionary<string, int> inventorySummary = new Dictionary<string, int>();


    public int totalSlotCount = 31;

    private void Awake()
    {
        // Singleton pattern to ensure only one instance of InventoryManager exists
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Initialize empty slots
        inventoryData.Clear();
        for (int i = 0; i < totalSlotCount; i++)
        {
            inventoryData.Add(null);
        }
    }

    private void Start()
    {
        // Check for corrupted data
        int nullCount = 0;
        int occupiedCount = 0;
        //for debugging purpose
        for (int i = 0; i < inventoryData.Count; i++)
        {
            if (inventoryData[i] == null)
            {
                nullCount++;
            }
            else
            {
                occupiedCount++;
                Debug.LogWarning($"Slot {i} is occupied: itemID='{inventoryData[i].getItemID}', amount={inventoryData[i].getAmount}");
                
                // Clean up invalid items
                if (string.IsNullOrEmpty(inventoryData[i].getItemID) || inventoryData[i].getAmount <= 0)
                {
                    Debug.Log($"Cleaning up invalid item at slot {i}");
                    inventoryData[i] = null;
                    nullCount++;
                    occupiedCount--;
                }
            }
        }
        
        Debug.Log($"Inventory Status: {nullCount} empty, {occupiedCount} occupied");
    }

    private void OnEnable()
    {
        GameEvents.OnGameInitialized += RegisterSystemReady;
    }

    private void OnDisable()
    {
        GameEvents.OnGameInitialized -= RegisterSystemReady;
    }

    private void RegisterSystemReady()
    {
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[InventoryManager] Initialized, but no GameInitializer found in this scene.");
        }
    }

    public void SwapItems(int fromIndex, int toIndex)
    {
        //Swaps items used in derag and drop
        InventoryItem temp = inventoryData[fromIndex];
        inventoryData[fromIndex] = inventoryData[toIndex];
        inventoryData[toIndex] = temp;

        if (InventoryUI.Instance != null)
            InventoryUI.Instance.Refresh();
    }
    public void TryStackItems(int sourceIndex, int targetIndex)
    {
        InventoryItem source = inventoryData[sourceIndex];
        InventoryItem target = inventoryData[targetIndex];

        if (source.getItemID == target.getItemID)
        {
            int maxStack = ItemDatabase.Instance.GetItem(target.getItemID).getMaxStackAmount;

            int remainder = target.addToStack(source.getAmount, maxStack);

            if (remainder <= 0)
            {
                inventoryData[sourceIndex] = null;
            }
            else
            {
                source.setAmount(remainder);
            }

            InventoryUI.Instance.Refresh();
        }
        else
        {
            SwapItems(sourceIndex, targetIndex);
        }
    }

    public int getItemAmount(string id)
    {
        if (inventorySummary.TryGetValue(id, out int total))
        {
            return total;
        }
        return 0;
    }
    public bool HasEmptySlot()
    {
        for (int i = 0; i < inventoryData.Count; i++)
        {
            if (inventoryData[i] == null) return true;
        }
        return false;
    }

    public int addItemToFirstEmptySlot(Item itemData, int amount)
    {
        if (itemData == null) return 0;

        for (int i = 0; i < inventoryData.Count; i++)
        {
            if (inventoryData[i] == null)
            {
                // Makes sure we don't exceed the max stack amount for this item
                int amountToPutInSlot = Mathf.Min(amount, itemData.getMaxStackAmount);

                float startingDurability = itemData.getCanBreak ? itemData.getMaxDurability : -1f;

                inventoryData[i] = new InventoryItem(itemData.getItemID, amountToPutInSlot, startingDurability);

                UpdateSummary(itemData.getItemID, amountToPutInSlot);
                InventoryUI.Instance.Refresh();
                // Return how much we successfully placed
                return amountToPutInSlot;
            }
        }
        return 0; // Error happened, no empty slot found
    }
    public bool AddItem(string id, int amount)
    {
        //Sends error if no item database exists
        if (ItemDatabase.Instance == null)
        {
            Debug.LogError("ItemDatabase.Instance is NULL!");
            return false;
        }
        int remainingAmount = amount;
        Item itemData = ItemDatabase.Instance.GetItem(id);
        //Sends error if item id does not exist in database
        if (itemData == null)
        {
            Debug.LogError($"Item ID '{id}' does not exist in Database!");
            return false;
        }

        Debug.Log($"Trying to add: {amount}x {itemData.getItemName} (ID: {id})");//to check what is being added

        // Checks if a stack already exist and if the item is stackable
        for (int i = 0; i < inventoryData.Count; i++)
            {
                if (inventoryData[i] != null && inventoryData[i].getItemID == id)
                {
                    int stackBefore = remainingAmount;
                    remainingAmount = inventoryData[i].addToStack(remainingAmount, itemData.getMaxStackAmount);

                    int addedToThisStack = stackBefore - remainingAmount; // Total asked minus what didn't fit
                    if (addedToThisStack > 0)
                    {
                        UpdateSummary(id, addedToThisStack);
                    }

                if (remainingAmount <= 0) break;
                // If this stack is full, continue to next one
                }
            }

        // Find empty slot for new stack
        while (remainingAmount > 0)
        {
            int added = addItemToFirstEmptySlot(itemData, remainingAmount);

            if (added == 0) break;//immediately stops the loop if no empty slot is found, preventing infinite loop

            remainingAmount -= added;
        }

        //refreshes ui after adding item
        if (InventoryUI.Instance != null)
            InventoryUI.Instance.Refresh();

        if (remainingAmount > 0) {
            Debug.LogWarning("Inventory is full!");
        }
        debugSummary();
        return remainingAmount <= 0;
    }

    public bool RemoveItem(string id, int amount)
    {
        if (!inventorySummary.TryGetValue(id, out int currentTotal) || currentTotal < amount)
        {
            Debug.LogWarning("Not enough items to remove.");
            return false;
        }

        int remainingToTake = amount;

        for (int i = 0; i < inventoryData.Count; i++)
        {
            if (remainingToTake <= 0) break;

            if (inventoryData[i] != null && inventoryData[i].getItemID == id)
            {
                remainingToTake = inventoryData[i].removeFromStack(remainingToTake);

                if (inventoryData[i].getAmount <= 0)
                {
                    inventoryData[i] = null;
                }
            }
        }

        UpdateSummary(id, -amount);

        if (InventoryUI.Instance != null) InventoryUI.Instance.Refresh();

        return true;
    }

    public bool removeItemAt(int index, int amountToRemove)
    {
        if (index < 0 || index >= inventoryData.Count || inventoryData[index] == null)
        {
            return false;
        }

        InventoryItem itemAt = inventoryData[index];

        if (itemAt != null)
        {
            string id = itemAt.getItemID;
            int amount = itemAt.getAmount;

            int actuallyRemoved = Mathf.Min(amountToRemove, itemAt.getAmount);

            itemAt.setAmount(amount - actuallyRemoved);
            if (itemAt.getAmount <= 0)
            {
                inventoryData[index] = null;
            }

            UpdateSummary(id, -actuallyRemoved);
        }

        if (InventoryUI.Instance != null)
        {
            InventoryUI.Instance.Refresh();
        }

        return true;
    }

    public bool splitStack(int index, int splitAmount)
    {
        if (index < 0 || inventoryData[index] == null) return false;

        if (!HasEmptySlot())
        {
            Debug.LogWarning("Cannot split: No empty slots available.");
            return false;
        }
        InventoryItem itemAt = inventoryData[index];
        int amountToSplit = Mathf.Min(splitAmount, itemAt.getAmount - 1);

        if (removeItemAt(index, amountToSplit))
        {
            return addItemToFirstEmptySlot(ItemDatabase.Instance.GetItem(itemAt.getItemID), amountToSplit) != 0;
        }

        return false;
    }
    public bool UpdateSummary(string id, int amount)
    {
        Item itemData = ItemDatabase.Instance.GetItem(id);
        if (itemData == null)
        {
            Debug.LogError($"'{id}' Not Found");
            return false;
        }
        if (inventorySummary.ContainsKey(id))
        {
            inventorySummary[id] += amount;

            if (inventorySummary[id] <= 0)
            {
                inventorySummary.Remove(id);
                Debug.Log($"Summary: '{id}' reached 0 and was removed from list.");
            }
            else
            {
                Debug.Log($"Summary: '{id}' is now {inventorySummary[id]} (Changed by {amount})");
            }
        }
        else
        {
            // Only add a new entry if we are adding items (amount > 0)
            if (amount > 0)
            {
                inventorySummary.Add(id, amount);
                Debug.Log($"Summary: Added new entry '{id}' X{amount}.");
            }
        }
        return true;
    }
    public void debugSummary()
    {
        foreach (var kvp in inventorySummary)
        {
            Debug.Log($"Summary: {kvp.Key} x{kvp.Value}");
        }
    }

    public InventorySaveData GetSaveData()
    {
        InventorySaveData saveData = new InventorySaveData();

        foreach (var item in inventoryData)
        {
            if (item == null)
            {
                saveData.slotsSaveData.Add(new InventorySlotSaveData("", 0, -1f));
            }
            else
            {
                saveData.slotsSaveData.Add(new InventorySlotSaveData(item.getItemID, item.getAmount, item.durability));
            }
        }
        return saveData;
    }

    public void LoadFromSaveData(InventorySaveData save)
    {
        inventoryData.Clear();
        inventorySummary.Clear();

        for (int i = 0; i  < save.slotsSaveData.Count; i++)
        {
            var slot = save.slotsSaveData[i];

            if (string.IsNullOrEmpty(slot.itemID))
            {
                inventoryData.Add(null);
            }
            else
            {
                InventoryItem newItem = new InventoryItem(slot.itemID, slot.amount, slot.durability);
                inventoryData.Add(newItem);
                UpdateSummary(slot.itemID, slot.amount);
            }
        }

        if (InventoryUI.Instance != null)
        {
            InventoryUI.Instance.Refresh();
        }
    }
}