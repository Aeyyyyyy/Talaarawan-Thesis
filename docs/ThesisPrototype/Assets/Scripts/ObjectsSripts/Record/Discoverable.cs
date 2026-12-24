using UnityEngine;

public class Discoverable : MonoBehaviour
{
    [SerializeField] private Records recordData;

    public string GetID()
    {
        if (recordData == null)
        {
            Debug.LogError($"Discoverable {gameObject.name} is not found in the Database");
            return null;
        }
        return recordData.getRecordID;
    }
}
