using System.Collections.Generic;
using UnityEngine;

public class GPUInstanceTreesManager : MonoBehaviour
{
    [Header("Hierarchy Root")]
    [SerializeField] private Transform forestRoot;

    [Header("Optimization Settings")]
    [SerializeField] private float maxDrawDistance = 150f;

    private Dictionary<string, TreeMatrixData> masterBatchData = new Dictionary<string, TreeMatrixData>();

    private List<DrawCommand> frameDrawCommands = new List<DrawCommand>();

    private const int BATCH_SIZE = 1023;

    private void Start()
    {
        if (forestRoot == null)
        {
            Debug.LogError("Forest Root is not assigned!");
            enabled = false;
            return;
        }

        ProcessForestHierarchy();
    }

    private void ProcessForestHierarchy()
    {
        masterBatchData.Clear();

        MeshFilter[] meshFilters = forestRoot.GetComponentsInChildren<MeshFilter>();
        int processedCount = 0;

        foreach (var mf in meshFilters)
        {
            if (mf.transform == transform || mf.sharedMesh == null) continue;

            MeshRenderer mr = mf.GetComponent<MeshRenderer>();
            if (mr == null) continue;

            Mesh mesh = mf.sharedMesh;
            Material[] materials = mr.sharedMaterials;
            Matrix4x4 matrix = mf.transform.localToWorldMatrix;

            int submeshCount = Mathf.Min(mesh.subMeshCount, materials.Length);

            for (int subIndex = 0; subIndex < submeshCount; subIndex++)
            {
                Material mat = materials[subIndex];
                if (mat == null) continue;

                mat.enableInstancing = true;

                string key = $"{mesh.GetInstanceID()}_{mat.GetInstanceID()}_{subIndex}";

                if (!masterBatchData.ContainsKey(key))
                {
                    masterBatchData[key] = new TreeMatrixData
                    {
                        mesh = mesh,
                        material = mat,
                        submeshIndex = subIndex
                    };
                }

                masterBatchData[key].matrices.Add(matrix);
            }

            Destroy(mr);
            Destroy(mf);
            processedCount++;
        }

        Debug.Log($"GPU Instancer successfully processed {processedCount} tree objects with distance culling support.");
    }

    private void Update()
    {
        if (Camera.main == null) return;

        Vector3 camPos = Camera.main.transform.position;
        frameDrawCommands.Clear();

        foreach (var pair in masterBatchData)
        {
            TreeMatrixData data = pair.Value;
            List<Matrix4x4> visibleMatrices = new List<Matrix4x4>();

            for (int i = 0; i < data.matrices.Count; i++)
            {
                Matrix4x4 mat = data.matrices[i];
                Vector3 treePos = new Vector3(mat.m03, mat.m13, mat.m23);

                if (Vector3.Distance(camPos, treePos) <= maxDrawDistance)
                {
                    visibleMatrices.Add(mat);
                }
            }

            for (int i = 0; i < visibleMatrices.Count; i += BATCH_SIZE)
            {
                int count = Mathf.Min(BATCH_SIZE, visibleMatrices.Count - i);
                Matrix4x4[] batchArray = new Matrix4x4[count];
                visibleMatrices.CopyTo(i, batchArray, 0, count);

                frameDrawCommands.Add(new DrawCommand
                {
                    mesh = data.mesh,
                    material = data.material,
                    submeshIndex = data.submeshIndex,
                    matrices = batchArray,
                    count = count
                });
            }
        }

        for (int i = 0; i < frameDrawCommands.Count; i++)
        {
            DrawCommand cmd = frameDrawCommands[i];
            Graphics.DrawMeshInstanced(
                cmd.mesh,
                cmd.submeshIndex,
                cmd.material,
                cmd.matrices,
            cmd.count,
                null,
                UnityEngine.Rendering.ShadowCastingMode.Off,
                false
            );
        }
    }
}
