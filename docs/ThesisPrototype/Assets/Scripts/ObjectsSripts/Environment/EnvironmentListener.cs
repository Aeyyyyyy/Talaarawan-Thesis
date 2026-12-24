using UnityEngine;

public class EnvironmentListener : MonoBehaviour
{
    [SerializeField] private EnvironmentEvents[] events;

    private void OnEnable()
    {
        GameEvents.OnQuestAccepted += HandleAccepted;
        GameEvents.OnQuestCompleted += HandleCompleted;
        GameEvents.OnQuestTurnedIn += HandleTurnedIn;
    }

    private void OnDisable()
    {
        GameEvents.OnQuestAccepted -= HandleAccepted;
        GameEvents.OnQuestCompleted -= HandleCompleted;
        GameEvents.OnQuestTurnedIn -= HandleTurnedIn;
    }

    private void HandleAccepted(string id) => HandleTrigger(id, EnvironmentEventType.QuestAccepted);
    private void HandleCompleted(string id) => HandleTrigger(id, EnvironmentEventType.QuestCompleted);
    private void HandleTurnedIn(string id) => HandleTrigger(id, EnvironmentEventType.QuestTurnedIn);

    private void HandleTrigger(string id, EnvironmentEventType triggeredPhase)
    {
        if (string.IsNullOrEmpty(id)) return;

        if (SaveGameState.IsLoadingGame)
        {
            return;
        }

        foreach (var eEvent in events)
        {
            if (eEvent.eventID == id && eEvent.eventType == triggeredPhase)
            {
                ExecuteEnvironmentActions(eEvent.targets);
            }
        }
    }

    private void ExecuteEnvironmentActions(EnvironmentEventTargets[] targets)
    {
        if (targets == null)
        {
            return;
        }

        foreach (var target in targets)
        {
            switch (target.action) 
            {
                case TargetAction.GiveItem:
                    InventoryManager.Instance.AddItem(target.targetID, (int)target.quantity);
                    break;
                case TargetAction.Teleport:
                    TeleportPlayerManager.Instance.TeleportPlayer(target.targetID);
                    break;
                case TargetAction.TimeChange:
                    TimeManager.Instance.setTime(target.quantity);
                    break;
                case TargetAction.TimeStop:
                    TimeManager.Instance.ToggleLockTime(true);
                    break;
                case TargetAction.TimeContinue:
                    TimeManager.Instance.ToggleLockTime(false);
                    break;
                case TargetAction.TeleportNPC:
                    if (NPCTeleporter.Instance != null && target.targetLocation != null)
                    {
                        NPCTeleporter.Instance.TeleportByID(target.targetID, target.targetLocation);
                    }
                    else
                    {
                        Debug.LogWarning($"[EnvironmentListener] TeleportNPC failed: Missing NPCTeleporter instance or targetLocation for NPC ID '{target.targetID}'.");
                    }
                    break;
                case TargetAction.MoveNPC:
                    if (NPCMovementManager.Instance != null && target.targetLocation != null)
                    {
                        NPCMovementManager.Instance.CommandMove(target.targetID, target.targetLocation);
                    }
                    else
                    {
                        Debug.LogWarning($"[EnvironmentListener] MoveNPC failed: Missing NPCMovementManager instance or targetLocation for NPC ID '{target.targetID}'.");
                    }
                    break;
                case TargetAction.FollowNPC:
                    if (NPCMovementManager.Instance != null && target.targetLocation != null)
                    {
                        NPCMovementManager.Instance.CommandMove(target.targetID, target.targetLocation, onArrival: null, requiresFollower: true);
                    }
                    else
                    {
                        Debug.LogWarning($"[EnvironmentListener] FollowNPC failed: Missing NPCMovementManager instance or targetLocation for NPC ID '{target.targetID}'.");
                    }
                    break;
                case TargetAction.ShowTutorial:
                    TutorialManager.Instance.StartTutorial(target.targetID);
                    break;
                case TargetAction.EnableDog:
                    DogManager.Instance.EnableDog();
                    break;
                case TargetAction.DisableDog:
                    DogManager.Instance.DisableDog();
                    break;
                case TargetAction.SetRespawnPoint:
                    PlayerAttribute playerAttr = FindAnyObjectByType<PlayerAttribute>();
                    if (playerAttr != null && !string.IsNullOrEmpty(target.targetID))
                    {
                        playerAttr.SetRespawnID(target.targetID);
                    }
                    else
                    {
                        Debug.LogWarning($"[EnvironmentListener] SetRespawnPoint failed: Missing PlayerAttribute or targetID.");
                    }
                    break;
                case TargetAction.ChangeGamePhase:
                    GamePhaseChanger phaseChanger = FindAnyObjectByType<GamePhaseChanger>();
                    if (phaseChanger != null)
                    {
                        if (int.TryParse(target.targetID, out int phaseNumber))
                        {
                            phaseChanger.ChangeGamePhase(phaseNumber);
                        }
                        else if (target.quantity > 0)
                        {
                            phaseChanger.ChangeGamePhase((int)target.quantity);
                        }
                        else
                        {
                            phaseChanger.ChangeGamePhase(GameSessionData.currentGamePhase + 1);
                        }
                    }
                    else
                    {
                        Debug.LogWarning("[EnvironmentListener] ChangeGamePhase failed: No GamePhaseChanger found in scene.");
                    }
                    break;
            }
        }
    }
}
