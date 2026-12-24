using UnityEngine;
using UnityEngine.AI;

public class BoarSpawn : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [SerializeField] private GameObject boarPrefab;
    [SerializeField] private int maxBoars = 5;
    [SerializeField] private string spawnerID;

    [Header("Placement")]
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private float navMeshSearchRadius = 10f;

    [SerializeField] private int currentBoarCount = 0;
    public int GetCurrentBoarCount => currentBoarCount;
    public string GetSpawnerID => spawnerID;

    private void OnEnable()
    {
        GameEvents.newDayStart += DailyPopulationRefresh;
        GameEvents.BoarKilled += OnBoarKilled;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= DailyPopulationRefresh;
        GameEvents.BoarKilled -= OnBoarKilled;
    }

    private void Start()
    {
        if (spawnArea == null)
        {
            Debug.LogError("Spawn area is not assigned. Please assign a BoxCollider to define the spawn area.");
            return;
        }

        if (GameSessionData.isNewGame) 
        {
            DailyPopulationRefresh();
        }
    }

    private void DailyPopulationRefresh()
    {
        int currentBoarExisting = currentBoarCount;

        if (currentBoarExisting < maxBoars)
        {
            int amountToSpawn = maxBoars - currentBoarExisting;
            Debug.Log($"Spawning {amountToSpawn} boars to maintain population.");
            SpawnBoars(amountToSpawn);
        }
    }

    private void SpawnBoars(int count)
    {
        Bounds bounds = spawnArea.bounds;

        int totalSafetyThresold = 100;
        int totalAttempts = 0;
        int spawnedThisPass = 0;

        while (spawnedThisPass < count && totalAttempts < totalSafetyThresold)
        {
            totalAttempts++;

            Vector3 randomPoint = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                bounds.min.y,
                Random.Range(bounds.min.z, bounds.max.z)
            );

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, navMeshSearchRadius, NavMesh.AllAreas))
            {
                GameObject newBoar = Instantiate(boarPrefab, hit.position, Quaternion.identity);

                if (newBoar.TryGetComponent(out BoarBehaviour boar))
                {
                    boar.spawnPointID = spawnerID;
                }

                currentBoarCount++;
                spawnedThisPass++;
            }
        }
    }

    private void OnBoarKilled(string id)
    {
        if (id == spawnerID)
        {
            currentBoarCount = Mathf.Max(0, currentBoarCount - 1);
        }
    }

    public void LoadPool(int count)
    {
        currentBoarCount = 0;
        SpawnBoars(count);
    }
}
