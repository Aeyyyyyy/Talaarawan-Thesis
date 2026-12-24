using UnityEngine;

[System.Serializable]
public class NPCDataSaveState
{
    public string npcID;
    public bool hasActiveMove;
    public float pX, pY, pZ;
    public float rX, rY, rZ, rW;
    public float destX, destY, destZ;
    public bool isPaused;
    public bool isWaitingForFollower;
    public bool hasPendingMove;
    public float pendingDestX, pendingDestY, pendingDestZ;
    public bool hasPendingRotation;
    public float pendingRotX, pendingRotY, pendingRotZ, pendingRotW;
    public bool pendingRequiresFollower;
}
