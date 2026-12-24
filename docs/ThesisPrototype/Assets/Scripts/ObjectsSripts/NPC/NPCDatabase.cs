using System.Collections.Generic;
using UnityEngine;

public class NPCDatabase : MonoBehaviour
{
    public static NPCDatabase Instance;
    public List<NPCData> allNPCs;

    private Dictionary<string, NPCData> npcLookUp = new Dictionary<string, NPCData>();

    private void Awake()
    {
        Instance = this;
        foreach (var n in allNPCs)
        {
            npcLookUp.Add(n.GetNpcID, n);
        }
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[NPCDatabase] Initialized, but no GameInitializer found in this scene.");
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

    public NPCData GetNPCByID(string id)
    {
        if (npcLookUp.TryGetValue(id, out NPCData data))
        {
            return data;
        }
        return null;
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
