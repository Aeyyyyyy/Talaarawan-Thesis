using UnityEngine;
using System.Collections.Generic;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    [SerializeField]private List<ItemPool> poolConfiguration = new List<ItemPool>();

    private Dictionary<string, Queue<GameObject>> poolDictionary;
    private Dictionary<string, ItemPool> poolConfigLookUp;
    private Dictionary<string, Transform> poolParentLookUp;

    private readonly List<IPoolable> poolableCache = new List<IPoolable>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializePool();
    }

    private GameObject CreateNewPoolObject(GameObject prefab, Transform parent)
    {
        GameObject obj = Instantiate(prefab, parent);
        obj.SetActive(false);
        return obj;
    }

    private void InitializePool()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
        poolConfigLookUp = new Dictionary<string, ItemPool>();
        poolParentLookUp = new Dictionary<string, Transform>();

        foreach (ItemPool itemPool in poolConfiguration)
        {
            if (itemPool == null || string.IsNullOrEmpty(itemPool.poolKey) || itemPool.prefab == null)
            {
                Debug.LogWarning($"Invalid pool configuration for key: {itemPool.poolKey}. Skipping this pool.");
                continue;
            }

            Queue<GameObject> objectPool = new Queue<GameObject>();

            GameObject parentContainer = new GameObject(itemPool.poolKey);
            parentContainer.transform.SetParent(transform);

            for (int i = 0; i < itemPool.initialSize; i++)
            {
                GameObject obj = CreateNewPoolObject(itemPool.prefab, parentContainer.transform);
                objectPool.Enqueue(obj);
            }

            poolDictionary[itemPool.poolKey] = objectPool;
            poolConfigLookUp[itemPool.poolKey] = itemPool;
            poolParentLookUp[itemPool.poolKey] = parentContainer.transform;
        }
    }

    public GameObject SpawnFromPool(string poolKey, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(poolKey))
        {
            Debug.LogError($"[ObjectPoolManager] Pool with key  '{poolKey}' does not exist!");
            return null;
        }

        Queue<GameObject> objectPool = poolDictionary[poolKey];

        if (objectPool.Count == 0)
        {
            ItemPool config = poolConfigLookUp[poolKey];
            if (config.expandable)
            {
                Transform parentTransform = poolParentLookUp[poolKey];
                GameObject newObj = CreateNewPoolObject(config.prefab, parentTransform);
                objectPool.Enqueue(newObj);
            }
            else
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{poolKey}' is empty and not expandable.");
                return null;
            }
        }

        GameObject objectToSpawn = objectPool.Dequeue();

        objectToSpawn.transform.SetPositionAndRotation(position, rotation);
        objectToSpawn.SetActive(true);

        objectToSpawn.GetComponents(poolableCache);
        for (int i = 0; i < poolableCache.Count; i++)
        {
            poolableCache[i].OnSpawnFromPool();
        }

        Debug.Log($"[ObjectPoolManager] Spawned object from pool '{poolKey}' at position {position}.");

        return objectToSpawn;
    }

    public T SpawnFromPool<T>(string poolKey, Vector3 position, Quaternion rotation) where T : Component
    {
        GameObject spawnedObj = SpawnFromPool(poolKey, position, rotation);
        if (spawnedObj == null) return null;

        return spawnedObj.GetComponent<T>();
    }

    public void ReturnToPool(string poolKey, GameObject obj)
    {
        if (obj == null) return;

        if (!poolDictionary.ContainsKey(poolKey))
        {
            Debug.LogError($"[ObjectPoolManager] Pool with key '{poolKey}' does not exist!");
            Destroy(obj);
            return;
        }

        obj.GetComponents(poolableCache);
        for (int i = 0; i < poolableCache.Count; i++)
        {
            poolableCache[i].OnReturnToPool();
        }

        obj.SetActive(false);
        poolDictionary[poolKey].Enqueue(obj);
    }
}
