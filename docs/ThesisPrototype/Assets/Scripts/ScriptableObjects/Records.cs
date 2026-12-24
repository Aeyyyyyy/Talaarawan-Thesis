using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Records", menuName = "Scriptable Objects/Records")]
public class Records : ScriptableObject
{
    [SerializeField] private string recordID;
    [SerializeField] private string recordName;
    [SerializeField] private Sprite recordImage;
    [SerializeField] private string recordDescription;
    [SerializeField] private string recordCategory;

    public string getRecordID => recordID;
    public string getRecordName => recordName;
    public Sprite getRecordImage => recordImage;
    public string getRecordDescription => recordDescription;
    public string getRecordCategory => recordCategory;
}
