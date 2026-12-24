using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TreeSpawner : MonoBehaviour, IProximityStreamable
{
    [Header("Spawner Settings")]
    public string spawnerID;
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private List<TreeSpawnerConfig> treeTypes = new List<TreeSpawnerConfig>();

    [Header("Ecology & Resource Capacity")]
    [SerializeField] private int maxTreesInArea = 20;
    [SerializeField] private int minAreaCapacity = 2;
    [SerializeField] private int daysToMature = 2;
    [SerializeField] private int adultMaxHealth = 5;
    [SerializeField] private float dailyRegenRate = 0.3f;

    [Header("Depletion Penalty")]
    [Tooltip("How much max capacity drops when a tree is completely harvested.")]
    [SerializeField] private int capacityLossPerHarvest = 1;

    [Header("Physics Settings")]
    [SerializeField] private LayerMask terrainLayer;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float yOffset = 0f;
    [SerializeField] private float spawnBufferRadius = 2.5f;

    [Header("Spawn Attempt Limits")]
    [Tooltip("Max placement attempts per desired tree before giving up (prevents infinite loops in dense areas).")]
    [SerializeField] private int maxAttemptsPerTree = 10;

    [SerializeField] private List<VirtualTreeData> virtualTrees = new List<VirtualTreeData>();
    private readonly List<GameObject> activeSpawnedTrees = new List<GameObject>();
    private bool isLoaded;

    public Bounds SpawnerBounds => spawnArea != null ? spawnArea.bounds : new Bounds(transform.position, Vector3.one * 20f);

    public void SetStreamState(bool isPlayerInRange, Vector3 playerPosition)
    {
        if (isPlayerInRange == isLoaded) return;

        isLoaded = isPlayerInRange;

        if (isLoaded)
        {
            MaterializeTreesFromPool();
        }
        else
        {
            ForceDespawnAll();
        }
    }

    public void UpdateProximityStreaming(Vector3 playerPosition) { }

    public void ForceDespawnAll()
    {
        RecycleAllActiveTrees();
    }

    private void OnEnable()
    {
        GameEvents.newDayStart += DailyPass;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= DailyPass;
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

    public void DailyPass()
    {
        for (int i = virtualTrees.Count - 1; i >= 0; i--)
        {
            VirtualTreeData tree = virtualTrees[i];

            if (tree.state == HarvestableTree.TreeState.Stump)
            {
                virtualTrees.RemoveAt(i);
                continue;
            }

            tree.ageInDays++;

            if (tree.state == HarvestableTree.TreeState.Sapling && tree.ageInDays >= daysToMature)
            {
                tree.state = HarvestableTree.TreeState.Adult;
                tree.health = adultMaxHealth;
            }
        }

        if (virtualTrees.Count < maxTreesInArea)
        {
            int availableCapacity = maxTreesInArea - virtualTrees.Count;
            int regenTarget = Mathf.CeilToInt(availableCapacity * dailyRegenRate);

            int totalMaxAttempts = regenTarget * maxAttemptsPerTree;
            int successfullySpawned = 0;

            for (int attempt = 0; attempt < totalMaxAttempts && successfullySpawned < regenTarget; attempt++)
            {
                if (GenerateVirtualTree(HarvestableTree.TreeState.Sapling))
                {
                    successfullySpawned++;
                }
            }
        }

        if (isLoaded)
        {
            MaterializeTreesFromPool();
        }
    }

    public void OnTreeHarvested(VirtualTreeData treeData)
    {
        if (maxTreesInArea > minAreaCapacity)
        {
            maxTreesInArea = Mathf.Max(minAreaCapacity, maxTreesInArea - capacityLossPerHarvest);
            Debug.Log($"[TreeSpawner:{spawnerID}] Area overharvested! New Max Capacity: {maxTreesInArea}");
        }
    }

    private bool GenerateVirtualTree(HarvestableTree.TreeState initialState = HarvestableTree.TreeState.Sapling)
    {
        if (treeTypes.Count == 0 || spawnArea == null) return false;

        TreeSpawnerConfig config = GetRandomTreeConfig();
        if (config == null) return false;

        Bounds bounds = spawnArea.bounds;
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);
        Vector3 rayStart = new Vector3(x, bounds.max.y + 10f, z);

        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, bounds.size.y + 30f, terrainLayer, QueryTriggerInteraction.Ignore))
        {
            Vector3 spawnPosition = hit.point + (hit.normal * yOffset);

            if (Physics.CheckSphere(spawnPosition, spawnBufferRadius, obstacleLayer, QueryTriggerInteraction.Ignore))
                return false;

            if (IsPositionOverlappingVirtualTrees(spawnPosition))
                return false;

            Quaternion slopeRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            Quaternion randomSpin = Quaternion.Euler(0, Random.Range(0, 360), 0);
            Quaternion finalRotation = slopeRotation * randomSpin;

            VirtualTreeData newTree = new VirtualTreeData(
                config.poolKey,
                spawnPosition,
                finalRotation,
                initialState,
                initialState == HarvestableTree.TreeState.Adult ? adultMaxHealth : 1
            );

            virtualTrees.Add(newTree);
            return true;
        }
        return false;
    }

    private bool IsPositionOverlappingVirtualTrees(Vector3 position)
    {
        float sqrBuffer = spawnBufferRadius * spawnBufferRadius;
        for (int i = 0; i < virtualTrees.Count; i++)
        {
            if ((virtualTrees[i].position - position).sqrMagnitude < sqrBuffer)
            {
                return true;
            }
        }
        return false;
    }

    private void MaterializeTreesFromPool()
    {
        ForceDespawnAll();

        for (int i = 0; i < virtualTrees.Count; i++)
        {
            SpawnPhysicalTree(virtualTrees[i]);
        }

        GameEvents.TriggerNewSpawnActivated();
    }

    private void SpawnPhysicalTree(VirtualTreeData vTree)
    {
        GameObject obj = ObjectPoolManager.Instance.SpawnFromPool(vTree.poolKey, vTree.position, vTree.rotation);
        if (obj == null) return;

        if (obj.TryGetComponent(out HarvestableTree treeScript))
        {
            treeScript.Setup(this, vTree);
        }

        activeSpawnedTrees.Add(obj);
    }

    private void RecycleAllActiveTrees()
    {
        for (int i = activeSpawnedTrees.Count - 1; i >= 0; i--)
        {
            GameObject obj = activeSpawnedTrees[i];
            if (obj != null && obj.activeInHierarchy)
            {
                if (obj.TryGetComponent(out HarvestableTree treeScript))
                {
                    ObjectPoolManager.Instance.ReturnToPool(treeScript.PoolKey, obj);
                }
            }
        }
        activeSpawnedTrees.Clear();
    }

    public void NewGameSpawn()
    {
        int initialCount = Mathf.RoundToInt(maxTreesInArea * 0.5f);
        for (int i = 0; i < initialCount; i++)
        {
            GenerateVirtualTree(HarvestableTree.TreeState.Adult);
        }
    }

    private TreeSpawnerConfig GetRandomTreeConfig()
    {
        if (treeTypes.Count == 0) return null;

        float total = 0f;
        for (int i = 0; i < treeTypes.Count; i++) total += treeTypes[i].weight;

        float roll = Random.Range(0f, total);
        float current = 0f;

        for (int i = 0; i < treeTypes.Count; i++)
        {
            current += treeTypes[i].weight;
            if (roll <= current) return treeTypes[i];
        }

        return treeTypes[treeTypes.Count - 1];
    }

    public TreeSpawnerSaveData GetSaveData()
    {
        List<VirtualTreeData> clonedTrees = new List<VirtualTreeData>();

        foreach (var tree in virtualTrees)
        {
            if (tree != null)
            {
                clonedTrees.Add(tree.Clone());
            }
        }

        return new TreeSpawnerSaveData(spawnerID, maxTreesInArea, clonedTrees);
    }

    public void LoadData(TreeSpawnerSaveData saveData)
    {
        if (saveData == null) return;

        RecycleAllActiveTrees();

        this.spawnerID = saveData.spawnerID;
        this.maxTreesInArea = saveData.maxTreesInArea;

        this.virtualTrees.Clear();
        if (saveData.savedVirtualTrees != null)
        {
            foreach (var savedTree in saveData.savedVirtualTrees)
            {
                this.virtualTrees.Add(savedTree.Clone());
            }
        }

        if (isLoaded)
        {
            MaterializeTreesFromPool();
        }
    }
}
