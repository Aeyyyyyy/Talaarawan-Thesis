using UnityEngine;

[System.Serializable]
public class SpawnableItems
{
    public string spawnID;
    public GameObject spawnPrefab;
    [Range(0, 100)]public float spawnChance;
}
