using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ForagableAreaSaveData
{
    public string spawnerID;
    public int maxAreaCapacity;
    public int lowAreaCapacity;
    public List<VirtualItem> savedVirtualItems = new List<VirtualItem>();
}
