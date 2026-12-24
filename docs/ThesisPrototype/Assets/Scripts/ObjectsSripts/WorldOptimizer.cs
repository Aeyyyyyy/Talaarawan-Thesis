using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WorldOptimizer : MonoBehaviour
{
    [Header("Target Tracking")]
    [SerializeField] private Transform playerTransform;

    [Header("Tier 1 culling")]
    [SerializeField] private float terrainCullDistance = 500f;
    [SerializeField] private float checkInterval = 1f;
    [SerializeField] private List<Terrain> terrainChunks;

    [Header("Tier 2 and 3 culling")]
    [SerializeField] private float largeDecorationCull = 150f;
    [SerializeField] private float smallDecorationCull = 40f;

    private void Start()
    {
        SetupLayerCulling();
        StartCoroutine(OptimizationLoop());
    }

    private void SetupLayerCulling()
    {
        float[] distances = new float[32];

        int smallLayer = LayerMask.NameToLayer("SmallDecoration");
        int largeLayer = LayerMask.NameToLayer("BigDecoration");

        if (smallLayer != -1) distances[smallLayer] = smallDecorationCull;
        if (largeLayer != -1) distances[largeLayer] = largeDecorationCull;

        Camera.main.layerCullDistances = distances;
    }

    private IEnumerator OptimizationLoop()
    {
        while (true)
        {
            UpdateTerrainVisibility();
            yield return new WaitForSeconds(checkInterval);
        }
    }

    public void UpdateTerrainVisibility()
    {
        if (playerTransform == null) return;

        Vector3 playerPos = playerTransform.position;

        foreach (Terrain terrain in terrainChunks)
        {
            if (terrain == null)
            {
                continue;
            }

            Vector3 terrainSize = terrain.terrainData.size;

            Vector3 center = terrain.transform.position + new Vector3 (terrainSize.x / 2, 0, terrainSize.z / 2);

            float distance = Vector3.Distance(playerPos, center);

            bool shouldBeActive = distance <= terrainCullDistance;

            if (terrain.enabled != shouldBeActive)
            {
                terrain.enabled = shouldBeActive;
            }
        }
    }
}
