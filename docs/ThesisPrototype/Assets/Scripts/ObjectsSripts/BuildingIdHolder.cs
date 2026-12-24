using UnityEngine;

public class BuildingIdHolder : MonoBehaviour
{
    [SerializeField] private string buildingId;

    public string GetBuildingID => buildingId;
}
