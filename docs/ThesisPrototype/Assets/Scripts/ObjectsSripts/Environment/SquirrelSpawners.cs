using UnityEngine;
using UnityEngine.AI;

public class SquirrelSpawners : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [SerializeField] private GameObject squirrelPrefab;
    [SerializeField] private int maxSquirrels = 5;
    [SerializeField] private string spawnerID;

    [Header("Placement")]
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private float navMeshSearchRadius = 10f;

    [SerializeField] private int currentSquirrelCount = 0;
    public int GetCurrentSquirrelCount => currentSquirrelCount;
    public string GetSpawnerID => spawnerID;

    private void OnEnable()
    {
        GameEvents.newDayStart += DailyPopulationRefresh;
        GameEvents.SquirrelKilled += OnSquirrelKilled;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= DailyPopulationRefresh;
        GameEvents.SquirrelKilled -= OnSquirrelKilled;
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
        int currentExisting = currentSquirrelCount;

        if (currentExisting < maxSquirrels)
        {
            int amountToSpawn = maxSquirrels - currentExisting;
            Debug.Log($"Spawning {amountToSpawn} squirrels to maintain population.");
            SpawnSquirrels(amountToSpawn);
        }
    }

    private void SpawnSquirrels(int count)
    {
        Bounds bounds = spawnArea.bounds;

        int totalSafetyThreshold = 100;
        int totalAttempts = 0;
        int spawnedThisPass = 0;

        while (spawnedThisPass < count && totalAttempts < totalSafetyThreshold)
        {
            totalAttempts++;

            Vector3 randomPoint = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                bounds.min.y,
                Random.Range(bounds.min.z, bounds.max.z)
            );

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, navMeshSearchRadius, NavMesh.AllAreas))
            {
                GameObject newSquirrel = Instantiate(squirrelPrefab, hit.position, Quaternion.identity);

                if (newSquirrel.TryGetComponent(out SquirrelBehaviour squirrel))
                {
                    squirrel.spawnerID = spawnerID;
                }

                currentSquirrelCount++;
                spawnedThisPass++;
            }
        }
    }

    private void OnSquirrelKilled(string id)
    {
        if (id == spawnerID)
        {
            currentSquirrelCount = Mathf.Max(0, currentSquirrelCount - 1);
        }
    }

    public void LoadPool(int count)
    {
        currentSquirrelCount = 0;
        SpawnSquirrels(count);
    }
}
