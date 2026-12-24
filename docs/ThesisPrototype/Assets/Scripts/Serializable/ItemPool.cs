using UnityEngine;

[System.Serializable]
public class ItemPool
{
    public string poolKey;
    public GameObject prefab;
    public int initialSize = 10;
    public bool expandable = true;
}
