using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class RecordManager : MonoBehaviour
{
    public static RecordManager Instance;

    [SerializeField] private List<RecordDiscovered> discoveredRecords = new List<RecordDiscovered>();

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

    public void RegisterDiscovery(string ID)
    {
        if (discoveredRecords.Any(r => r.GetRecordID() == ID)) return;

        RecordDiscovered newDiscovery = new RecordDiscovered(ID);
        discoveredRecords.Add(newDiscovery);
        DiaryManager.Instance.RegisterDiscoveryToDiary(ID);
        Records data = RecordDatabase.Instance.GetRecordByID(ID);

        if (data != null)
        {
            Debug.Log($"New record discovered: {data.getRecordName}");
        }
    }

    public List<string> GetSaveData()
    {
        return discoveredRecords.Select(r => r.GetRecordID()).ToList();
    }

    public void LoadFromSaveData(List<string> savedIDs)
    {
        discoveredRecords.Clear();
        foreach (string id in savedIDs)
        {
            discoveredRecords.Add(new RecordDiscovered(id));

            DiaryManager.Instance.RegisterDiscoveryToDiary(id);
        }
    }
}
