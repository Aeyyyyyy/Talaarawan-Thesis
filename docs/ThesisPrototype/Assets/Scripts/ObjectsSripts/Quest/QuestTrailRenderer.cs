using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(LineRenderer))]
public class QuestTrailRenderer : MonoBehaviour
{
    [Header("Tracking Control")]
    [SerializeField] private Transform player;
    [SerializeField] private float updateRate = 0.2f;
    [SerializeField] private float visibilityDistance = 2.5f;
    [SerializeField] private float lineOffsetUp = 0.25f;
    [SerializeField] private float smoothSpeed = 15f;
    [SerializeField] private float sampleDensity = 1.0f;

    private LineRenderer lineRenderer;
    private NavMeshPath navMeshPath;
    private Transform currentTarget;
    private float nextUpdateTime;

    private Vector3[] targetPosition = new Vector3[0];

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        navMeshPath = new NavMeshPath();
        lineRenderer.positionCount = 0;
    }

    private void OnEnable()
    {
        GameEvents.OnQuestAccepted += RefreshTrail;
        GameEvents.OnQuestUpdated += RefreshTrail;
        GameEvents.OnGameLoad += DelayedTrailRefresh;
        GameEvents.OnQuestCompleted += RefreshTrail;
        GameEvents.OnQuestTurnedIn += ClearTrail;
        GameEvents.OnQuestAction += RefreshTrailWithArgs;
        GameEvents.NewSpawnActivated += RefreshTrail;
    }

    private void OnDisable()
    {
        GameEvents.OnQuestUpdated -= RefreshTrail;
        GameEvents.OnQuestAccepted -= RefreshTrail;
        GameEvents.OnGameLoad -= DelayedTrailRefresh;
        GameEvents.OnQuestCompleted -= RefreshTrail;
        GameEvents.OnQuestTurnedIn -= ClearTrail;
        GameEvents.OnQuestAction -= RefreshTrailWithArgs;
        GameEvents.NewSpawnActivated -= RefreshTrail;
    }

    private void Update()
    {
        if (currentTarget == null)
        {
            return;
        }

        if (Time.time >= nextUpdateTime)
        {
            nextUpdateTime = Time.time + updateRate;
            CalculatePathPoints();
        }

        SmoothUpdateLineRenderer();
    }

    private void RefreshTrail(string questID) => EvaluateActiveGoalTarget();
    private void RefreshTrail() => EvaluateActiveGoalTarget();
    private void ClearTrail(string questID) => BreakTarget();

    private void RefreshTrailWithArgs(GoalType type, string id, int amount)
    {
        EvaluateActiveGoalTarget();
    }

    private void DelayedTrailRefresh()
    {
        StartCoroutine(DelayedRefreshTrailCoroutine());
    }
    private System.Collections.IEnumerator DelayedRefreshTrailCoroutine()
    {
        yield return new WaitForEndOfFrame();
        EvaluateActiveGoalTarget();
    }

    private void EvaluateActiveGoalTarget()
    {
        if (QuestManager.Instance == null || QuestSceneRegistry.Instance == null)
        {
            Debug.LogWarning("QuestTrailRenderer: QuestManager or ActiveQuest or QuestSceneRegistry is null. Cannot evaluate active goal target.");
            BreakTarget();
            return;
        }

        Quest activeQuest = QuestManager.Instance.ActiveQuest;

        if (activeQuest == null)
        {
            Debug.LogWarning("QuestTrailRenderer: Active quest is null. Cannot evaluate active goal target.");
            return;
        }

        if (activeQuest.IsAllGoalsReached())
        {
            string turnInTargetID = activeQuest.GetTurnInTargetID;
            if (!string.IsNullOrEmpty(turnInTargetID))
            {
                Transform turnInTransform = QuestSceneRegistry.Instance.GetTransform(turnInTargetID);
                if (turnInTransform != null)
                {
                    currentTarget = turnInTransform;
                    return;
                }
                else
                {
                    Debug.LogWarning("QuestTrailRenderer: Turn-in target transform is null. Cannot set current target. Target: " + turnInTargetID);
                }
            }

            BreakTarget();
            return;
        }

        QuestGoal[] activeGoals = QuestManager.Instance.GetQuestProgressData();

        if (activeGoals != null && activeGoals.Length > 0)
        {
            foreach (QuestGoal goal in activeGoals)
            {
                if (goal.isReached())
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(goal.pathingClueID))
                {
                    Transform targetTransform = null;

                    if (goal.findNearestInScene && ObjectRegistry.Instance != null && player != null)
                    {
                        targetTransform = ObjectRegistry.Instance.GetNearestTransform(goal.pathingClueID, player.position);
                    }
                    else
                    {
                        targetTransform = QuestSceneRegistry.Instance.GetTransform(goal.pathingClueID);
                    }

                    if (targetTransform != null)
                    {
                        currentTarget = targetTransform;
                        return;
                    }
                    else
                    {
                        Debug.LogWarning("QuestTrailRenderer: Target transform for pathing clue ID is null. Clue ID: " + goal.pathingClueID);
                    }
                }
            }
        }

        BreakTarget();
    }

    private void CalculatePathPoints()
    {
        if (currentTarget == null || player == null)
        {
            return;
        }

        if (!currentTarget.gameObject.activeInHierarchy)
        {
            BreakTarget();
            return;
        }
        
        Vector3 sourcePosition = player.position;
        if (NavMesh.SamplePosition(sourcePosition, out NavMeshHit hit, 3.0f, NavMesh.AllAreas))
        {
            sourcePosition = hit.position;
        }
        else
        {
            lineRenderer.positionCount = 0;
            return;
        }

        float distance = Vector3.Distance(sourcePosition, currentTarget.position);
        if (distance <= visibilityDistance)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        Vector3 snappedTargetPosition = currentTarget.position;
        if (NavMesh.SamplePosition(currentTarget.position, out NavMeshHit targetHit, 4.0f, NavMesh.AllAreas))
        {
            snappedTargetPosition = targetHit.position;
        }
        else
        {
            lineRenderer.positionCount = 0;
            return;
        }

        if (NavMesh.CalculatePath(sourcePosition, snappedTargetPosition, NavMesh.AllAreas, navMeshPath))
        {
            List<Vector3> detailedPoints = new List<Vector3>();

            for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
            {
                Vector3 startCorner = navMeshPath.corners[i];
                Vector3 endCorner = navMeshPath.corners[i + 1];

                float segmentDistance = Vector3.Distance(startCorner, endCorner);
                int divisions = Mathf.Max(1, Mathf.RoundToInt(segmentDistance / sampleDensity));

                for (int j = 0; j <= divisions; j++)
                {
                    float t = (float)j / divisions;
                    Vector3 interpolatedPoint = Vector3.Lerp(startCorner, endCorner, t);

                    Vector3 rayOrigin = interpolatedPoint + Vector3.up * 2.0f;

                    if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit groundHit, 5.0f))
                    {
                        detailedPoints.Add(groundHit.point + Vector3.up * lineOffsetUp);
                    }
                    else if (NavMesh.SamplePosition(interpolatedPoint, out NavMeshHit terrainHit, 4.0f, NavMesh.AllAreas))
                    {
                        detailedPoints.Add(terrainHit.position + Vector3.up * lineOffsetUp);
                    }
                    else
                    {
                        detailedPoints.Add(interpolatedPoint + Vector3.up * lineOffsetUp);
                    }
                }
            }

            targetPosition = detailedPoints.ToArray();

            if (lineRenderer.positionCount != targetPosition.Length)
            {
                lineRenderer.positionCount = targetPosition.Length;
                for (int i = 0; i < targetPosition.Length; i++)
                {
                    lineRenderer.SetPosition(i, targetPosition[i]);
                }
            }
        }
    }

    private void SmoothUpdateLineRenderer()
    {
        if (targetPosition == null || targetPosition.Length == 0) return;

        for (int i = 0; i < lineRenderer.positionCount; i++)
        {
            if (i >= targetPosition.Length) break;

            Vector3 currentPos = lineRenderer.GetPosition(i);
            Vector3 smoothedPos = Vector3.Lerp(currentPos, targetPosition[i], Time.deltaTime * smoothSpeed);
            lineRenderer.SetPosition(i, smoothedPos);
        }
    }

    private void BreakTarget()
    {
        currentTarget = null;
        lineRenderer.positionCount = 0;
    }
}
