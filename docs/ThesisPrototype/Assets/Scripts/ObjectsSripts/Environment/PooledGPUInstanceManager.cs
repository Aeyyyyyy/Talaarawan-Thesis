using System.Collections.Generic;
using UnityEngine;

public class PooledGPUInstanceManager : MonoBehaviour
{
    public static PooledGPUInstanceManager Instance { get; private set; }

    [Header("Optimization Settings")]
    [SerializeField] private float maxDrawDistance = 150f;

    private Dictionary<string, PoolBatchData> activeBatches = new Dictionary<string, PoolBatchData>();
    private const int BATCH_SIZE = 1023;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterMesh(Mesh mesh, Material material, int submeshIndex, Matrix4x4 matrix)
    {
        if (mesh == null || material == null) return;
        string key = $"{mesh.GetInstanceID()}_{material.GetInstanceID()}_{submeshIndex}";

        if (!activeBatches.ContainsKey(key))
        {
            activeBatches[key] = new PoolBatchData
            {
                mesh = mesh,
                material = material,
                submeshIndex = submeshIndex
            };
        }

        if (!activeBatches[key].matrices.Contains(matrix))
        {
            activeBatches[key].matrices.Add(matrix);
        }
    }

    public void UnregisterMesh(Mesh mesh, Material material, int submeshIndex, Matrix4x4 matrix)
    {
        if (mesh == null || material == null) return;
        string key = $"{mesh.GetInstanceID()}_{material.GetInstanceID()}_{submeshIndex}";

        if (activeBatches.ContainsKey(key))
        {
            activeBatches[key].matrices.Remove(matrix);
        }
    }

    private void LateUpdate()
    {
        if (Camera.main == null) return;
        Vector3 camPos = Camera.main.transform.position;

        foreach (var pair in activeBatches)
        {
            PoolBatchData data = pair.Value;
            List<Matrix4x4> visibleMatrices = new List<Matrix4x4>();

            for (int i = 0; i < data.matrices.Count; i++)
            {
                Matrix4x4 mat = data.matrices[i];
                Vector3 pos = new Vector3(mat.m03, mat.m13, mat.m23);

                if (Vector3.Distance(camPos, pos) <= maxDrawDistance)
                {
                    visibleMatrices.Add(mat);
                }
            }

            for (int i = 0; i < visibleMatrices.Count; i += BATCH_SIZE)
            {
                int count = Mathf.Min(BATCH_SIZE, visibleMatrices.Count - i);
                Matrix4x4[] batchArray = new Matrix4x4[count];
                visibleMatrices.CopyTo(i, batchArray, 0, count);

                Graphics.DrawMeshInstanced(
                    data.mesh,
                    data.submeshIndex,
                    data.material,
                    batchArray,
                    count,
                    null,
                    UnityEngine.Rendering.ShadowCastingMode.Off,
                    false
                );
            }
        }
    }
}
