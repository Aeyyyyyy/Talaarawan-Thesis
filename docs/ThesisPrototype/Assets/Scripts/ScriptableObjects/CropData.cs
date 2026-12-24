using UnityEngine;

[CreateAssetMenu(fileName = "CropData", menuName = "Scriptable Objects/CropData")]
public class CropData : ScriptableObject
{
    [SerializeField] private string cropName;
    [SerializeField] private int yieldAmount;
    [SerializeField] private int daysToGrow;
    [SerializeField] private GameObject[] stagePrefabs;
    [SerializeField] private string itemToHarvest;

    public string GetCropName => cropName;
    public int GetYieldAmount => yieldAmount;
    public int GetDaysToGrow => daysToGrow;
    public GameObject[] GetStagePrefabs => stagePrefabs;
    public string GetItemToHarvest => itemToHarvest;
}
