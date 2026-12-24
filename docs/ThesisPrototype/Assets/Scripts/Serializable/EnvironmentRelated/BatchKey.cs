using UnityEngine;

public class BatchKey
{
    public Mesh mesh;
    public Material material;
    public int submeshIndex;

    public override bool Equals(object obj)
    {
        if (obj is BatchKey other)
            return mesh == other.mesh && material == other.material && submeshIndex == other.submeshIndex;
        return false;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + (mesh != null ? mesh.GetHashCode() : 0);
            hash = hash * 23 + (material != null ? material.GetHashCode() : 0);
            hash = hash * 23 + submeshIndex.GetHashCode();
            return hash;
        }
    }
}
