using UnityEngine;

public class VillageCreator : MonoBehaviour
{
    [SerializeField] private GameObject villageRoot;
    [SerializeField] private int spawnPhase;
    [SerializeField] private int deactivatePhase;

    private bool shouldBeActive => GameSessionData.currentGamePhase >= spawnPhase && (deactivatePhase <= 0 || GameSessionData.currentGamePhase < deactivatePhase);

    private void Awake()
    {
        if (villageRoot == null)
        {
            Debug.LogError($"[VillageCreator] Village Root is not assigned on {gameObject.name}!");
        }
    }
    private void OnEnable()
    {
        GameEvents.OnGamePhaseChanged += EvaluateVillageState;
    }

    private void OnDisable()
    {
        GameEvents.OnGamePhaseChanged -= EvaluateVillageState;
    }

    private void Start()
    {
        EvaluateVillageState(GameSessionData.currentGamePhase);
    }
    public void EvaluateVillageState(int currentPhase)
    {
        if (villageRoot == null) return;

        bool isSpawned = currentPhase >= spawnPhase;
        bool isDeactivated = deactivatePhase > 0 && currentPhase == deactivatePhase;

        villageRoot.SetActive(isSpawned && !isDeactivated);

        Debug.Log($"[VillageCreator] Evaluating Phase. Current Phase: {currentPhase}, Spawn Phase: {spawnPhase}, Deactivate Phase: {deactivatePhase} -> Village Active: {shouldBeActive}");
    }

    public void ActivateVillage(int phase)
    {
        if (villageRoot == null) return;

        if (phase == spawnPhase)
        {
            villageRoot.SetActive(true);
        }
    }

    public void DeactivateVillage(int phase)
    {
        if (villageRoot == null || deactivatePhase <= 0) return;

        if (phase == deactivatePhase)
        {
            villageRoot.SetActive(false);
        }
    }
}
