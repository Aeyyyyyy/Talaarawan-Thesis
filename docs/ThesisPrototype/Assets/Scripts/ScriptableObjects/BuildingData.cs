using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Scriptable Objects/BuildingData")]
public class BuildingData : ScriptableObject
{
    [SerializeField] private string structureName;
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private GameObject structurePrefab;
    [SerializeField] private bool isDismantable;
    [SerializeField] private LayerMask allowedLayers;
    [SerializeField] private string itemID;

    public string GetStructureName => structureName;
    public GameObject GetGhostPrefab => ghostPrefab;
    public GameObject GetStructurePrefab => structurePrefab;
    public bool GetIsDismantable => isDismantable;
    public LayerMask GetAllowedLayers => allowedLayers;
    public string GetItemID => itemID;
}
