using System.Collections.Generic;
using UnityEngine;

public class TradableDatabase : MonoBehaviour
{
    public static TradableDatabase Instance;
    [SerializeField] private Tradables[] tradables;
    private Dictionary<string, Tradables> tradableCheck = new Dictionary<string, Tradables>();
    public IReadOnlyCollection<Tradables> AllTradables => tradables;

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

        foreach (var tradable in tradables)
        {
            if (tradable == null)
            {
                Debug.LogError("TradableDatabase contains a NULL");
                continue;
            }
            if (string.IsNullOrEmpty(tradable.TradableID))
            {
                Debug.LogError($"Tradable '{tradable.name}' not found!");
                continue;
            }
            if (!tradableCheck.ContainsKey(tradable.TradableID))
            {
                tradableCheck.Add(tradable.TradableID, tradable);
            }
            else
            {
                Debug.LogWarning($"Duplicate tradableID detected: '{tradable.TradableID}'");
            }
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

    public Tradables getTradable(string id)
    {
        if (tradableCheck.TryGetValue(id, out Tradables tradablesResult))
        {
            return tradablesResult;
        }
        else
        {
            Debug.LogError($"Tradable with ID '{id}' not found!");
            return null;
        }
    }

    public bool HasTradable(string id)
    {
        return tradableCheck.ContainsKey(id);
    }
    public Tradables[] GetAllTradables()
    {
        return tradables;
    }
    private void RegisterSystemReady()
    {
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[TradableDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }
}
