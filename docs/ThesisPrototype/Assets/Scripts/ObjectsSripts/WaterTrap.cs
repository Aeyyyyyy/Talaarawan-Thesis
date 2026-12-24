using System.Collections.Generic;
using UnityEngine;

public class WaterTrap : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject waterTrapPrefab;
    [SerializeField] private string[] possibleCatches;
    [SerializeField] private LayerMask requireLayer;

    [Header("Configurations")]
    [SerializeField] private float catchChance = 0.5f;
    [SerializeField] private int maxCatchCount = 15;
    [SerializeField] private int lowCatchThreshold = 3;
    [SerializeField] private int highCatchThreshold = 8;

    private List<string> caughtItems = new List<string>();

    private void OnEnable()
    {
        GameEvents.newDayStart += RefreshTrap;
    }
    private void OnDisable()
    {
        GameEvents.newDayStart -= RefreshTrap;
    }

    private void RefreshTrap()
    {
        if (!Physics.CheckSphere(transform.position, 1f, requireLayer))
        {
            return;
        }

        float roll = Random.value;

        if (roll > catchChance)
        {
            Debug.Log("Trap failed to catch anything");
            return;
        }

        int amountToCatch = (roll < 0.2f) ? Random.Range(lowCatchThreshold + 1, highCatchThreshold + 1) : Random.Range(1, lowCatchThreshold + 1);
        int amountLimit = maxCatchCount - caughtItems.Count;
        int finalAmountToCatch = Mathf.Clamp(amountToCatch, 0, amountLimit);

        AddItemsToTrap(finalAmountToCatch);
    }

    private void AddItemsToTrap(int count)
    {
        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, possibleCatches.Length);
            caughtItems.Add(possibleCatches[randomIndex]);
            Debug.Log($"Added to trap: {possibleCatches[randomIndex]}");
        }
    }

    public void Collect()
    {
        if (!Physics.CheckSphere(transform.position, 1f, requireLayer))
        {
            Debug.Log("Trap is not in the right location.");
            return;
        }

        if (caughtItems.Count > 0)
        {
            foreach (string itemId in caughtItems)
            {
                InventoryManager.Instance.AddItem(itemId, 1);
                GameEvents.TriggerQuestAction(GoalType.Kill, itemId, 1);
            }
            GameEvents.TriggerQuestAction(GoalType.Harvest, "item_fishtrap", 1);
            caughtItems.Clear();
            WaterfallAnnouncer.Instance?.Announce($"Collected items from fishtrap.");
        }
        else
        {
            WaterfallAnnouncer.Instance?.Announce($"Fishtrap is empty. Check again tomorrow.");
            Debug.Log("No items to harvest.");
        }
    }

    public InventorySaveData GetTrapSaveData()
    {
        InventorySaveData data = new InventorySaveData();
        foreach (string id in caughtItems)
        {
            data.slotsSaveData.Add(new InventorySlotSaveData(id, 1, -1f));
        }
        return data;
    }

    public void LoadTrapData(InventorySaveData data)
    {
        caughtItems.Clear();
        if (data == null || data.slotsSaveData == null)
        {
            return;
        }

        foreach (var slot in data.slotsSaveData)
        {
            if (!string.IsNullOrEmpty(slot.itemID))
            {
                caughtItems.Add(slot.itemID);
            }
        }
    }
}
