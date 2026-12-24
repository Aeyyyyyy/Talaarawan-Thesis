using UnityEngine;
using System;

[System.Serializable]
public class VirtualTreeData
{
    public string poolKey;
    public Vector3 position;
    public Quaternion rotation;
    public HarvestableTree.TreeState state;
    public int health;
    public int ageInDays;

    public VirtualTreeData(string poolKey, Vector3 position, Quaternion rotation, HarvestableTree.TreeState state, int health, int ageInDays = 0)
    {
        this.poolKey = poolKey;
        this.position = position;
        this.rotation = rotation;
        this.state = state;
        this.health = health;
        this.ageInDays = ageInDays;
    }

    public VirtualTreeData() { }

    public VirtualTreeData(VirtualTreeData other)
    {
        if (other == null) return;

        this.poolKey = other.poolKey;
        this.position = other.position;
        this.rotation = other.rotation;
        this.state = other.state;
        this.health = other.health;
        this.ageInDays = other.ageInDays;
    }

    public VirtualTreeData Clone()
    {
        return new VirtualTreeData(this);
    }
}
