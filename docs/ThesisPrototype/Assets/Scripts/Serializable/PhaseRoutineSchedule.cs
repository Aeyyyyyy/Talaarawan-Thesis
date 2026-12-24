using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PhaseRoutineSchedule
{
    public int gamePhase;
    public Transform initialSpawnPoint;
    public List<RoutineNode> scheduledNodes;
}
