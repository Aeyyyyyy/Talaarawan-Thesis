using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TreeSpawnerSaveData
{
    public string spawnerID;
    public int maxTreesInArea;
    public List<VirtualTreeData> savedVirtualTrees = new List<VirtualTreeData>();

    public TreeSpawnerSaveData()
    {
        savedVirtualTrees = new List<VirtualTreeData>();
    }

    public TreeSpawnerSaveData(string spawnerID, int maxTreesInArea, List<VirtualTreeData> savedVirtualTrees)
    {
        this.spawnerID = spawnerID;
        this.maxTreesInArea = maxTreesInArea;
        this.savedVirtualTrees = savedVirtualTrees ?? new List<VirtualTreeData>();
    }
}
