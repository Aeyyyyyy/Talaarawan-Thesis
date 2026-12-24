using UnityEngine;

public class FishSpawn : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private int fishCount = 10;
    [SerializeField] private BoxCollider spawnArea;
    [SerializeField] private string fishTag = "Fish";
    [SerializeField] private LayerMask fishLayer;

    [Header("Fish References")]
    [SerializeField] private Transform player;
    [SerializeField] private CharacterController playerController;
    public string spawnID;
    private void OnEnable()
    {
        GameEvents.newDayStart += spawnFishDaily;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= spawnFishDaily;
    }

    private void Start()
    {
        if (spawnArea == null)
        {
            Debug.LogError("Spawn area is not assigned.");
            return;
        }
        if (GameSessionData.isNewGame)
        {
            spawnFishDaily();
        }
    }

    void FishInVolume(int count)
    {
        Bounds bounds = spawnArea.bounds;

        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPoint = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z)
            );
            GameObject spawnedFish = Instantiate(fishPrefab, spawnPoint, Quaternion.identity);

            if (spawnedFish.TryGetComponent(out FishAi ai))
            {
                ai.SetPlayerReference(spawnArea, player, playerController);
            }
        }
    }

    void spawnFishDaily()
    {
        int currentFishCount = GetCurrentFishCount();

        if (currentFishCount < fishCount)
        {
            int amountToSpawn = fishCount - currentFishCount;
            FishInVolume(amountToSpawn);
            Debug.Log($"Daily Regen: Spawning {amountToSpawn} fish to reach capacity.");
        }
    }

    public int GetCurrentFishCount()
    {
        Collider[] hits = Physics.OverlapBox(spawnArea.bounds.center, spawnArea.bounds.extents, Quaternion.identity, fishLayer);
        int count = 0;
        foreach (var hit in hits)
        {
            if (hit.CompareTag(fishTag)) count++;
        }
        return count;
    }

    public FishArea GetSaveData()
    {
        return new FishArea
        {
            spawnerID = spawnID,
            currentFishCount = GetCurrentFishCount()
        };
    }

    public void LoadData(FishArea data)
    {
        ClearFish();

        FishInVolume(data.currentFishCount);
    }

    private void ClearFish()
    {
        Collider[] hits = Physics.OverlapBox(spawnArea.bounds.center, spawnArea.bounds.extents, Quaternion.identity, fishLayer);
        foreach (var hit in hits)
        {
            if (hit.CompareTag(fishTag))
            {
                Destroy(hit.gameObject);
            }
        }
    }
}
