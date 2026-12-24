using UnityEngine;

public struct DrawCommand
{
    public Mesh mesh;
    public Material material;
    public int submeshIndex;
    public Matrix4x4[] matrices;
    public int count;
}
