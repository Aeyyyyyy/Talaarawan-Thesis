using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class RecordDatabase : MonoBehaviour
{
    public static RecordDatabase Instance;

    [SerializeField] private List<Records> allRecords;

    private Dictionary<string, Records> recordRegistry = new Dictionary<string, Records>();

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

        foreach (var record in allRecords)
        {
            if (record != null && !recordRegistry.ContainsKey(record.getRecordID))
            {
                recordRegistry.Add(record.getRecordID, record);
            }
        }
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[RecordDatabase] Initialized, but no GameInitializer found in this scene.");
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

    public Records GetRecordByID(string id)
    {
        if (recordRegistry.TryGetValue(id, out Records foundRecord))
        {
            return foundRecord;
        }
        return null;
    }

    public List<Records> GetAllRecords()
    {
        return recordRegistry.Values.ToList();
    }

    private void RegisterSystemReady()
    {
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[RecordDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }
}
