using UnityEngine;

public enum EnvironmentEventType
{
    QuestAccepted,
    QuestCompleted,
    QuestTurnedIn,
    OnGameStateTransition,
    OnPlayerSleep,
    OnPlayerPassOut,
}
[System.Serializable]
public class EnvironmentEvents
{
    public string eventID;
    public EnvironmentEventType eventType;
    public EnvironmentEventTargets[] targets;
}
