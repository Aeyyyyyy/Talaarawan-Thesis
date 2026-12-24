using UnityEngine;
[System.Serializable]
public class RecordDiscovered
{
    private string recordID;

    public RecordDiscovered(string recordID)
    {
        this.recordID = recordID;
    }

    public string GetRecordID()
    {
        return recordID;
    }
}
