using System.Collections.Generic;
using UnityEngine;

public class TreeMatrixData
{
    public Mesh mesh;
    public Material material;
    public int submeshIndex;
    public List<Matrix4x4> matrices = new List<Matrix4x4>();
}
