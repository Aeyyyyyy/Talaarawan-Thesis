using UnityEngine;

public enum TargetAction
{
    GiveItem,
    Teleport,
    TimeChange,
    TimeStop,
    TimeContinue,
    TeleportNPC,
    MoveNPC,
    FollowNPC,
    ShowTutorial,
    EnableDog,
    DisableDog,
    SetRespawnPoint,
    ChangeGamePhase
}

[System.Serializable]
public class EnvironmentEventTargets
{
    public string targetID;
    public float quantity;
    public TargetAction action;
    public Transform targetLocation;
}
