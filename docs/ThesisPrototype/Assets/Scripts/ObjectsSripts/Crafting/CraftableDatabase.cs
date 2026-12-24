using UnityEngine;
using System.Collections.Generic;

public class CraftableDatabase : MonoBehaviour
{
    public static CraftableDatabase Instance;
    [SerializeField]private List<Craftables> craftables;
    private Dictionary<string, Craftables> craftableCheck = new Dictionary<string, Craftables>();
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        foreach (var craftable in craftables)
        {
            if (craftable == null)
            {
                Debug.LogError("CraftableDatabase: One of the craftables in the list is null. Please check the inspector.");
                continue;
            }
            if (string.IsNullOrEmpty(craftable.getCraftableID))
            {
                Debug.LogError("CraftableDatabase: Craftable with empty ID found. Please check the inspector.");
                continue;
            }
            if (!craftableCheck.ContainsKey(craftable.getCraftableID))
            {
                craftableCheck.Add(craftable.getCraftableID, craftable);
            }
            else
            {
                Debug.LogError($"CraftableDatabase: Duplicate craftable ID '{craftable.getCraftableID}' found. Please check the inspector.");
            }
        }
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[CraftableDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }

    private void OnEnable()
    {
        GameEvents.OnGameInitialized += RegisterSystemReady;
    }

    private void OnDisable()
    {
        GameEvents.OnGameInitialized -= RegisterSystemReady;
    }
    public Craftables getCraftable(string id)
    {
        if (craftableCheck.TryGetValue(id, out Craftables result))
        {
            return result;
        }
        else
        {
            Debug.Log("Craftable not found in the database");
            return null;
        }
    }
    public Craftables getCraftableByIndex(int index)
    {
        if (index >= 0 && index < craftables.Count)
        {
            return craftables[index];
        }
        else
        {
            Debug.LogError($"Index {index} is out of range for CraftableDatabase.");
            return null;
        }
    }
    public int getCraftableCount()
    {
        return craftables.Count;
    }
    public Dictionary<string, Craftables> getDictionary()
    {
        // Returns the entire dictionary to the UI
        return craftableCheck;
    }
    private void RegisterSystemReady()
    {
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[NPCDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }

}
