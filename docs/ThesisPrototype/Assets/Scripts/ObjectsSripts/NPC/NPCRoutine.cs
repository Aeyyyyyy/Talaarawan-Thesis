using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NPCRoutine : MonoBehaviour
{
    [SerializeField] private List<PhaseRoutineSchedule> phaseSchedules;

    [SerializeField] private float movementTimeout = 25f;
    [SerializeField] private float arrivalThreshold = 0.5f; 

    private Coroutine currentRoutineCoroutine;
    private string npcID;
    private RoutineNode activeRoutineNode;
    private int currentLoadedPhase = -1;

    public bool OnQuest = false;

    private void Awake()
    {
        npcID = GetComponent<NPCIdentity>()?.npcIdentity?.GetNpcID;
    }

    private void OnEnable()
    {
        GameEvents.OnHourChange += HandleHourChange;
        GameEvents.OnGamePhaseChanged += HandleGamePhaseChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnHourChange -= HandleHourChange;
        GameEvents.OnGamePhaseChanged -= HandleGamePhaseChanged;
    }

    private void HandleGamePhaseChanged(int newPhase)
    {
        if (OnQuest) return;

        EvaluatePhaseAndRoutine(TimeManager.Instance.currentTime, forceReposition: true);
    }

    private void HandleHourChange(float currentHour)
    {
        if (OnQuest) return;

        float randomOffset = Random.Range(0f, 0.4f);
        StartCoroutine(StaggeredEvaluation(currentHour, randomOffset));
    }

    public void ForceEvaluateRoutine(float currentHour, bool forceReposition = false)
    {
        if (OnQuest) return;
        EvaluatePhaseAndRoutine(currentHour, forceReposition);
    }

    private IEnumerator StaggeredEvaluation(float currentHour, float delay)
    {
        yield return new WaitForSeconds(delay);
        EvaluatePhaseAndRoutine(currentHour, forceReposition: false);
    }

    private void EvaluatePhaseAndRoutine(float currentHour, bool forceReposition)
    {
        PhaseRoutineSchedule activeSchedule = GetScheduleForPhase(GameSessionData.currentGamePhase);

        if (activeSchedule == null) return;

        bool isInitialLoad = currentLoadedPhase == -1;
        bool phaseChanged = currentLoadedPhase != activeSchedule.gamePhase;

        currentLoadedPhase = activeSchedule.gamePhase;

        if (forceReposition || (phaseChanged && !isInitialLoad))
        {
            activeRoutineNode = null;

            if (activeSchedule.initialSpawnPoint != null && NPCTeleporter.Instance != null)
            {
                Debug.Log($"[NPCRoutine] Teleporting NPC '{npcID}' to initial spawn point due to phase change or forced reposition.");
                NPCTeleporter.Instance.TeleportByID(npcID, activeSchedule.initialSpawnPoint);
            }
        }

        RoutineNode currentTask = GetTaskForHour(activeSchedule.scheduledNodes, currentHour);

        if (currentTask != null && (currentTask != activeRoutineNode || forceReposition || phaseChanged))
        {
            ExecuteTask(currentTask);
        }
    }

    private PhaseRoutineSchedule GetScheduleForPhase(int phase)
    {
        if (phaseSchedules == null || phaseSchedules.Count == 0) return null;

        foreach (var schedule in phaseSchedules)
        {
            if (schedule.gamePhase == phase)
            {
                return schedule;
            }
        }

        return phaseSchedules[0];
    }

    private RoutineNode GetTaskForHour(List<RoutineNode> nodes, float hour)
    {
        if (nodes == null || nodes.Count == 0) return null;

        RoutineNode activeNode = null;
        float highestStartHour = -1f;

        foreach (var node in nodes)
        {
            if (node.startHour <= hour && node.startHour > highestStartHour)
            {
                highestStartHour = node.startHour;
                activeNode = node;
            }
        }

        if (activeNode == null)
        {
            foreach (var node in nodes)
            {
                if (node.startHour > highestStartHour)
                {
                    highestStartHour = node.startHour;
                    activeNode = node;
                }
            }
        }

        return activeNode;
    }

    private void ExecuteTask(RoutineNode task)
    {
        activeRoutineNode = task;

        if (currentRoutineCoroutine != null)
        {
            StopCoroutine(currentRoutineCoroutine);
            NPCMovementManager.Instance.StopNPC(npcID);
        }

        currentRoutineCoroutine = StartCoroutine(TaskRoutine(task));
    }

    private IEnumerator TaskRoutine(RoutineNode task)
    {
        if (task.targetLocation1 == null) yield break;

        if (task.targetLocation2 == null)
        {
            yield return StartCoroutine(MoveAndWaitAtLocation(task.targetLocation1, 0f));
            yield break;
        }

        Transform currentTarget = task.targetLocation1;

        while (true)
        {
            yield return StartCoroutine(MoveAndWaitAtLocation(currentTarget, task.idleDuration));
            currentTarget = (currentTarget == task.targetLocation1) ? task.targetLocation2 : task.targetLocation1;
        }
    }

    private IEnumerator MoveAndWaitAtLocation(Transform target, float waitTime)
    {
        bool arrived = false;
        float elapsedTime = 0f;

        NPCMovementManager.Instance.CommandMove(npcID, target, () =>
        {
            arrived = true;
        });

        while (!arrived && elapsedTime < movementTimeout)
        {
            yield return new WaitForSeconds(0.5f);
            elapsedTime += 0.5f;

            if (Vector3.Distance(transform.position, target.position) <= arrivalThreshold)
            {
                arrived = true;
            }
        }

        if (!arrived)
        {
            Debug.LogWarning($"[NPCRoutine] NPC '{npcID}' timed out attempting to reach '{target.name}'. Teleporting to target.");

            if (NPCTeleporter.Instance != null)
            {
                NPCTeleporter.Instance.TeleportByID(npcID, target);
            }
        }

        if (waitTime > 0)
        {
            yield return new WaitForSeconds(waitTime);
        }
    }
}
