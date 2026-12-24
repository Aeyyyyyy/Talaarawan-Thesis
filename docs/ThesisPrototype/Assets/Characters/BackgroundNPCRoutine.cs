
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(BackgroundNPCAgent))]
public class BackgroundNPCRoutine : MonoBehaviour
{
    private BackgroundNPCAgent backgroundAgent;
    private Coroutine wanderCoroutine;

    [Header("Wandering")]
    [SerializeField] private bool enableWandering = true;

    [Tooltip("Maximum horizontal distance from the starting position.")]
    [SerializeField] private float wanderRadius = 5f;

    [Tooltip("Minimum time to wait before choosing another destination.")]
    [SerializeField] private float minWaitTime = 5f;

    [Tooltip("Maximum time to wait before choosing another destination.")]
    [SerializeField] private float maxWaitTime = 12f;

    [Tooltip("How long the NPC waits for a movement to finish.")]
    [SerializeField] private float movementTimeout = 20f;

    [Tooltip("How close the NPC must be to its destination.")]
    [SerializeField] private float arrivalThreshold = 0.5f;

    [Tooltip("Number of random destination attempts per wander cycle.")]
    [SerializeField] private int maxDestinationAttempts = 10;

    [Header("Destination")]
    [Tooltip("Optional center for wandering. If empty, uses the starting position.")]
    [SerializeField] private Transform wanderCenter;

    [SerializeField] private float destinationSampleRadius = 3f;

    private Vector3 homePosition;
    private bool isWandering;

    public bool IsWandering => isWandering;

    private void Awake()
    {
        backgroundAgent = GetComponent<BackgroundNPCAgent>();
        homePosition = wanderCenter != null
            ? wanderCenter.position
            : transform.position;
    }

    private void OnEnable()
    {
        if (backgroundAgent == null)
        {
            backgroundAgent = GetComponent<BackgroundNPCAgent>();
        }

        if (enableWandering)
        {
            StartWandering();
        }
    }

    private void OnDisable()
    {
        StopWandering();
    }

    public void StartWandering()
    {
        if (backgroundAgent == null)
        {
            backgroundAgent = GetComponent<BackgroundNPCAgent>();
        }

        if (backgroundAgent == null || isWandering)
            return;

        isWandering = true;
        wanderCoroutine = StartCoroutine(WanderRoutine());
    }

    public void StopWandering()
    {
        isWandering = false;

        if (wanderCoroutine != null)
        {
            StopCoroutine(wanderCoroutine);
            wanderCoroutine = null;
        }

        if (backgroundAgent != null)
        {
            backgroundAgent.StopMoving();
        }
    }

    public void SetWanderCenter(Transform newCenter)
    {
        wanderCenter = newCenter;

        if (wanderCenter != null)
        {
            homePosition = wanderCenter.position;
        }
        else
        {
            homePosition = transform.position;
        }
    }

    public void ResetWanderCenter()
    {
        homePosition = transform.position;
    }

    private IEnumerator WanderRoutine()
    {
        // Give the agent time to initialize and join the NavMesh.
        yield return new WaitUntil(() =>
            backgroundAgent != null &&
            backgroundAgent.IsOnNavMesh);

        while (isWandering)
        {
            float waitTime = Random.Range(
                minWaitTime,
                Mathf.Max(minWaitTime, maxWaitTime));

            yield return new WaitForSeconds(waitTime);

            if (!isWandering)
                break;

            if (!backgroundAgent.IsOnNavMesh)
                continue;

            if (!TryGetRandomDestination(out Vector3 destination))
                continue;

            bool moveStarted = backgroundAgent.MoveTo(destination);

            if (!moveStarted)
                continue;

            float elapsedTime = 0f;

            while (isWandering &&
                   backgroundAgent.IsMoving &&
                   elapsedTime < movementTimeout)
            {
                // Update elapsed time smoothly.
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            if (!isWandering)
                break;

            if (backgroundAgent.IsMoving)
            {
                // Stop a movement that takes too long.
                backgroundAgent.StopMoving();
            }

            // The next loop waits again before selecting a destination.
        }

        isWandering = false;
        wanderCoroutine = null;
    }

    private bool TryGetRandomDestination(out Vector3 destination)
    {
        destination = transform.position;

        Vector3 center = wanderCenter != null
            ? wanderCenter.position
            : homePosition;

        int attempts = Mathf.Max(1, maxDestinationAttempts);

        for (int i = 0; i < attempts; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;

            Vector3 candidate = new Vector3(
                center.x + randomCircle.x,
                center.y,
                center.z + randomCircle.y);

            if (!NavMesh.SamplePosition(
                candidate,
                out NavMeshHit hit,
                destinationSampleRadius,
                NavMesh.AllAreas))
            {
                continue;
            }

            // Avoid selecting the NPC's current position.
            if (Vector3.Distance(
                transform.position,
                hit.position) <= arrivalThreshold)
            {
                continue;
            }

            destination = hit.position;
            return true;
        }

        return false;
    }
}
