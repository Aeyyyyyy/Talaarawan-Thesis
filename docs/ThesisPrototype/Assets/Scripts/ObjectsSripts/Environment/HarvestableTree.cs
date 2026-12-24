using UnityEngine;

public class HarvestableTree : MonoBehaviour, IPoolable
{
    public enum TreeState { Sapling, Adult, Stump }

    [Header("Item Settings")]
    [SerializeField] private string woodItemID = "item_wood";
    [SerializeField] private int woodDropAmount = 5;

    [Header("Mesh References")]
    [SerializeField] private GameObject saplingMesh;
    [SerializeField] private GameObject treeMesh;
    [SerializeField] private GameObject stumpMesh;

    [Header("Tree Effects")]
    [SerializeField] private ParticleSystem deathEffect;

    private TreeSpawner parentSpawner;
    private VirtualTreeData targetData;

    public string PoolKey => targetData != null ? targetData.poolKey : woodItemID;

    public void OnSpawnFromPool() {}

    public void OnReturnToPool()
    {
        UnregisterTree();

        parentSpawner = null;
        targetData = null;
    }

    public void Setup(TreeSpawner spawner, VirtualTreeData data)
    {
        parentSpawner = spawner;
        targetData = data;

        UpdateVisuals();
    }

    public void GetHit(int damage = 1)
    {
        if (targetData == null || targetData.state != TreeState.Adult) return;

        targetData.health -= damage;

        if (targetData.health <= 0)
        {
            Harvest();
        }
    }

    private void Harvest()
    {
        bool added = InventoryManager.Instance != null && InventoryManager.Instance.AddItem(woodItemID, woodDropAmount);

        if (added)
        {
            targetData.state = TreeState.Stump;
            targetData.health = 0;
            GameEvents.TriggerQuestAction(GoalType.Harvest, woodItemID);
            GameEvents.TriggerQuestAction(GoalType.Gather, woodItemID, woodDropAmount);

            if (parentSpawner != null)
            {
                parentSpawner.OnTreeHarvested(targetData);
            }

            if (deathEffect != null)
            {
                Instantiate(deathEffect, transform.position, deathEffect.transform.rotation, transform);
            }
            WaterfallAnnouncer.Instance?.Announce($"Tree harvested. {woodDropAmount} drops added to inventory.");
            UpdateVisuals();
        }
        else
        {
            WaterfallAnnouncer.Instance?.Announce($"Inventory full, could not pick up item.");
            Debug.LogWarning("[HarvestableTree] Inventory full!");
            targetData.health = 1;
        }
    }

    public void UpdateVisuals()
    {
        if (targetData == null) return;

        if (saplingMesh) saplingMesh.SetActive(targetData.state == TreeState.Sapling);
        if (treeMesh) treeMesh.SetActive(targetData.state == TreeState.Adult);
        if (stumpMesh) stumpMesh.SetActive(targetData.state == TreeState.Stump);

        if (targetData.state == TreeState.Adult)
        {
            RegisterTree();
        }
        else
        {
            UnregisterTree();
        }
    }

    private void RegisterTree()
    {
        if (!string.IsNullOrEmpty(woodItemID) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Register(woodItemID, transform);

            if (targetData != null && !string.IsNullOrEmpty(targetData.poolKey))
            {
                ObjectRegistry.Register(targetData.poolKey, transform);
            }
        }
    }

    private void UnregisterTree()
    {
        if (ObjectRegistry.Instance != null)
        {
            if (!string.IsNullOrEmpty(woodItemID))
            {
                ObjectRegistry.Unregister(woodItemID, transform);
            }
            if (targetData != null && !string.IsNullOrEmpty(targetData.poolKey))
            {
                ObjectRegistry.Unregister(targetData.poolKey, transform);
            }
        }
    }

    public bool CanBeHarvested()
    {
        return targetData != null && targetData.state == TreeState.Adult;
    }
}
