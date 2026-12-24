using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ForagableSpawn : MonoBehaviour, IProximityStreamable
{
    [Header("Spawn Configurations")]
    [SerializeField] private List<SpawnableItems> itemPool = new List<SpawnableItems>();
    [SerializeField] private BoxCollider spawnPoint;
    public string spawnerID;

    [Header("Decay Configurations")]
    [SerializeField] private int maxItemInArea = 50;
    [SerializeField] private int maxAreaCapacity = 50;
    [SerializeField] private int lowAreaCapacity = 20;
    [SerializeField] private float regenRate = 0.5f;

    [Header("Physics Settings")]
    [SerializeField] private LayerMask terrainLayer;
    [SerializeField] private float yoffset = 0.5f;
    [SerializeField] private float spawnBufferRadius = 2f;
    [SerializeField] private LayerMask obstacleLayer;

    private readonly List<GameObject> activeSpawnedItems = new List<GameObject>();
    [SerializeField]private List<VirtualItem> virtualItems = new List<VirtualItem>();
    private bool isLoaded;

    #region IProximityStreamable Implementation

    public Bounds SpawnerBounds => spawnPoint != null ? spawnPoint.bounds : new Bounds(transform.position, Vector3.one * 10f);

    public void SetStreamState(bool isPlayerInRange, Vector3 playerPosition)
    {
        if (isPlayerInRange == isLoaded) return;

        isLoaded = isPlayerInRange;

        if (isLoaded)
        {
            MaterializeItemsFromPool();
            Debug.Log($"[ForagableSpawn:{spawnerID}] Player entered range. Materializing items.");
        }
        else
        {
            ForceDespawnAll();
        }
    }

    public void UpdateProximityStreaming(Vector3 playerPosition)
    {


    }

    public void ForceDespawnAll()
    {
        RecycleAllActiveItems();
    }

    #endregion

    private void OnEnable()
    {
        GameEvents.newDayStart += DailyRegen;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= DailyRegen;
        if (WorldStreamManager.Instance != null)
        {
            WorldStreamManager.Instance.UnregisterSpawner(this);
        }

        ForceDespawnAll();
    }

    private void Start()
    {
        if (GameSessionData.isNewGame)
        {
            NewGameSpawn();
        }

        if (WorldStreamManager.Instance != null)
        {
            WorldStreamManager.Instance.RegisterSpawner(this);
        }
    }
    public void DailyRegen()
    {
        if (maxAreaCapacity <= virtualItems.Count) return;

        float maxRegen = Mathf.Ceil(maxAreaCapacity * regenRate);
        float lowRegen = Mathf.Ceil(lowAreaCapacity * regenRate);

        int spawnAmount = Random.Range((int)lowRegen, (int)maxRegen);
        int itemsToAdd = Mathf.Min(spawnAmount, maxItemInArea - virtualItems.Count);

        for (int i = 0; i < itemsToAdd; i++)
        {
            GenerateVirtualItem();
        }
    }

    private void GenerateVirtualItem()
    {
        if (itemPool.Count == 0) return;

        SpawnableItems itemToSpawn = GetRandomSpawnable();
        if (itemToSpawn == null) return;

        Bounds bounds = spawnPoint.bounds;
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);

        Vector3 rayStart = new Vector3(x, bounds.max.y + 5f, z);

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, bounds.size.y + 20f, terrainLayer, QueryTriggerInteraction.Ignore))
        {
            Vector3 spawnPosition = hit.point + (hit.normal * yoffset);

            if (Physics.CheckSphere(spawnPosition, spawnBufferRadius, obstacleLayer, QueryTriggerInteraction.Ignore)) return;

            Quaternion slopeRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Quaternion randomSpin = Quaternion.Euler(0, Random.Range(0, 360), 0);
            Quaternion finalRotation = slopeRotation * randomSpin;

            VirtualItem newItem = new VirtualItem(itemToSpawn.spawnID, spawnPosition, finalRotation);
            virtualItems.Add(newItem);

            if (isLoaded)
            {
                SpawnPhysicalObject(newItem);
            }
        }
    }

    private void MaterializeItemsFromPool()
    {
        ForceDespawnAll();

        for (int i = 0; i < virtualItems.Count; i++)
        {
            SpawnPhysicalObject(virtualItems[i]);
        }

        GameEvents.TriggerNewSpawnActivated();
    }

    private void SpawnPhysicalObject(VirtualItem vItem)
    {
        GameObject spawnedItem = ObjectPoolManager.Instance.SpawnFromPool(vItem.spawnId, vItem.position, vItem.rotation);

        if (spawnedItem == null)
        {
            Debug.LogError($"[ForagableSpawn:{spawnerID}] ObjectPoolManager failed to return an object for key: {vItem.spawnId}", this);
            return;
        }

        if (spawnedItem.TryGetComponent(out PickupItem pickUpScript))
        {
            pickUpScript.Setup(this, vItem.position);
        }

        activeSpawnedItems.Add(spawnedItem);
    }

    public void OnItemHarvested(Vector3 itemPosition)
    {
        int index = virtualItems.FindIndex(v => Vector3.Distance(v.position, itemPosition) < 0.1f);
        if (index != -1)
        {
            virtualItems.RemoveAt(index);
        }

        if (maxAreaCapacity > 1) maxAreaCapacity--;
        if (lowAreaCapacity > 1) lowAreaCapacity--;
    }

    private void RecycleAllActiveItems()
    {
        for (int i = activeSpawnedItems.Count - 1; i >= 0; i--)
        {
            GameObject item = activeSpawnedItems[i];
            if (item != null && item.activeInHierarchy)
            {
                if (item.TryGetComponent(out PickupItem pickup))
                {
                    ObjectPoolManager.Instance.ReturnToPool(pickup.ItemID, item);
                }
                else
                {
                    string id = GetIDFromPrefab(item);
                    if (!string.IsNullOrEmpty(id))
                    {
                        ObjectPoolManager.Instance.ReturnToPool(id, item);
                    }
                }
            }
        }
        activeSpawnedItems.Clear();
    }

    public void NewGameSpawn()
    {
        int initialCount = Mathf.RoundToInt(maxAreaCapacity * 0.5f);
        for (int i = 0; i < initialCount; i++)
        {
            GenerateVirtualItem();
        }
    }

    private SpawnableItems GetRandomSpawnable()
    {
        float totalChance = 0;
        foreach (var item in itemPool) totalChance += item.spawnChance;

        float randomValue = Random.Range(0, totalChance);
        float currentChance = 0;

        foreach (var item in itemPool)
        {
            currentChance += item.spawnChance;
            if (randomValue <= currentChance) return item;
        }
        return null;
    }

    private string GetIDFromPrefab(GameObject instance)
    {
        foreach (var item in itemPool)
        {
            if (instance.name.StartsWith(item.spawnPrefab.name)) return item.spawnID;
        }
        return null;
    }

    public ForagableAreaSaveData GetSaveData()
    {
        return new ForagableAreaSaveData
        {
            spawnerID = this.spawnerID,
            maxAreaCapacity = this.maxAreaCapacity,
            lowAreaCapacity = this.lowAreaCapacity,
            savedVirtualItems = new List<VirtualItem>(this.virtualItems)
        };
    }

    public void LoadData(ForagableAreaSaveData data)
    {
        ForceDespawnAll();

        this.maxAreaCapacity = data.maxAreaCapacity;
        this.lowAreaCapacity = data.lowAreaCapacity;
        this.virtualItems = new List<VirtualItem>(data.savedVirtualItems);

        if (isLoaded)
        {
            MaterializeItemsFromPool();
        }
    }
}
