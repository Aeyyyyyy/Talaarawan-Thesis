using System.Collections;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    public static GameInitializer Instance;

    [Header("Configure Total Systems That Need to Report Ready")]
    [SerializeField] private int totalRequiredSystems = 3;
    [SerializeField] private int systemsNeededInLoadedGame = 1;
    private int currentReadySystems = 0;

    public bool IsFullyInitialized => currentReadySystems >= totalRequiredSystems;

    private void Awake()
    {
        Instance = this;
        currentReadySystems = 0;

        if (!GameSessionData.isNewGame)
        {
            totalRequiredSystems += systemsNeededInLoadedGame;
        }
    }

    private IEnumerator Start()
    {
        yield return null;

        GameEvents.TriggerGameInitialized();
    }

    public void RegisterSystemReady()
    {
        currentReadySystems++;
        Debug.Log($"[GameInitializer] System reported ready. {currentReadySystems}/{totalRequiredSystems}");
    }
}
