using UnityEngine;

[System.Serializable]
public struct VirtualItem
{
    public string spawnId;
    public Vector3 position;
    public Quaternion rotation;

    public VirtualItem(string spawnID, Vector3 position, Quaternion rotation)
    {
        this.spawnId = spawnID;
        this.position = position;
        this.rotation = rotation;
    }
}
