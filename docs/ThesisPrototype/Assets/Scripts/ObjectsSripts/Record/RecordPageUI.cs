using System.Collections.Generic;
using UnityEngine;

public class RecordPageUI : MonoBehaviour
{
    [Header("Slots (Prefabs)")]
    [SerializeField] private RecordEntryUI recordEntryPrefabA;
    [SerializeField] private RecordEntryUI recordEntryPrefabB;

    public void DisplayPageData(List<string> idsToBind)
    {
        recordEntryPrefabA.SetData(null);
        recordEntryPrefabB.SetData(null);

        if (recordEntryPrefabA == null)
        {

        }
        if (recordEntryPrefabB == null)
        {

        }

        if (idsToBind.Count > 0)
        {
            Records dataA = RecordDatabase.Instance.GetRecordByID(idsToBind[0]);
            recordEntryPrefabA.SetData(dataA);
        }

        if (idsToBind.Count > 1)
        {
            Records dataB = RecordDatabase.Instance.GetRecordByID(idsToBind[1]);
            recordEntryPrefabB.SetData(dataB);
        }
    }
}
