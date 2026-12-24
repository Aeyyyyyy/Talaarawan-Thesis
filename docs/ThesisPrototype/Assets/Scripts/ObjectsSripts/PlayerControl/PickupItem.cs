using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItem : MonoBehaviour, IPoolable
{
    [SerializeField] private string itemID;
    [SerializeField] private int amount = 1;

    private ForagableSpawn assignedManager;
    private Vector3 originalPosition;

    public string ItemID => itemID;

    public void Setup(ForagableSpawn manager, Vector3 spawnPos)
    {
        assignedManager = manager;
        originalPosition = spawnPos;
    }

    #region IPoolable Implementation

    public void OnSpawnFromPool()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = true;

        gameObject.SetActive(true);

        if (!string.IsNullOrEmpty(itemID) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Register(itemID, transform);
        }
    }

    public void OnReturnToPool()
    {
        if (!string.IsNullOrEmpty(itemID) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Unregister(itemID, transform);
        }

        assignedManager = null;
    }

    #endregion

    public void OnPickedup(GameObject picker)
    {
        bool wasAdded = InventoryManager.Instance.AddItem(itemID, amount);

        if (wasAdded)
        {
            if (assignedManager != null)
            {
                assignedManager.OnItemHarvested(originalPosition);
            }

            Item data = ItemDatabase.Instance.GetItem(itemID);
            string name = (data != null) ? data.getItemName : "Unknown Item";

            GameEvents.TriggerQuestAction(GoalType.Gather, itemID, amount);
            GameEvents.TriggerQuestAction(GoalType.Harvest, itemID, amount);
            WaterfallAnnouncer.Instance?.Announce($"Picked up {amount} x {name}");

            Debug.Log($"Picked up {amount} x {name}");

            ObjectPoolManager.Instance.ReturnToPool(itemID, gameObject);
        }
        else
        {
            WaterfallAnnouncer.Instance?.Announce($"Inventory full, could not pick up item.");
            Debug.Log("Inventory full, could not pick up item.");
        }
    }
}
