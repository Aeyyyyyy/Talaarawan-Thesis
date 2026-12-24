
using UnityEngine;
using UnityEngine.AI;
using System;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class NPCAgent : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    private Coroutine currentMovementCoroutine;

    public bool IsPaused { get; private set; }
    public bool isWaitingForFollower { get; private set; }

    public bool IsMoving
    {
        get
        {
            if (navMeshAgent == null ||
                !navMeshAgent.enabled ||
                !navMeshAgent.isOnNavMesh ||
                navMeshAgent.isStopped ||
                IsPaused ||
                isWaitingForFollower)
            {
                return false;
            }

            if (navMeshAgent.pathPending)
                return true;

            if (navMeshAgent.hasPath &&
                navMeshAgent.remainingDistance >
                navMeshAgent.stoppingDistance + 0.1f)
            {
                return true;
            }

            return navMeshAgent.velocity.sqrMagnitude > 0.01f;
        }
    }

    private Vector3 pendingDestination;
    private Quaternion? pendingRotation;
    private Action pendingOnArrival;
    private bool pendingRequiresFollower;
    private bool hasPendingMove = false;
    private Quaternion? originalRotationBeforeInteraction;
    private Coroutine currentRotationCoroutine;

    private Transform player;
    private string currentAnimationState = "";

    [Header("Animation")]
    [SerializeField] private Animator npcAnimator;

    [Header("Movement")]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float maxFollowerDistance = 6.0f;
    [SerializeField] private float resumeFollowerDistance = 3.5f;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        // Automatically find the Animator if it was not assigned.
        if (npcAnimator == null)
        {
            npcAnimator = GetComponent<Animator>();

            if (npcAnimator == null)
                npcAnimator = GetComponentInChildren<Animator>();
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Start()
    {
        if (NPCMovementManager.Instance != null)
        {
            NPCIdentity identity = GetComponent<NPCIdentity>();

            if (identity != null &&
                identity.npcIdentity != null &&
                !string.IsNullOrEmpty(identity.npcIdentity.GetNpcID))
            {
                NPCMovementManager.Instance.RegisterAgent(
                    identity.npcIdentity.GetNpcID,
                    this
                );
            }
        }

        // Set the correct initial animation.
        UpdateAnimationState();
    }

    private void Update()
    {
        UpdateAnimationState();
    }

    // ---------------------------------------------------------
    // AUTOMATIC ANIMATION CONTROL
    // ---------------------------------------------------------

    
private void UpdateAnimationState()
{
    if (npcAnimator == null)
        return;

    if (navMeshAgent == null ||
        !navMeshAgent.enabled ||
        !navMeshAgent.isOnNavMesh ||
        IsPaused)
    {
        SetAnimation("isIdle");
        return;
    }

    if (isWaitingForFollower)
    {
        SetAnimation("isWaving");
        return;
    }

    // Check actual movement instead of merely having a destination.
    Vector3 velocity = navMeshAgent.velocity;
    velocity.y = 0f;

    bool actuallyMoving =
        !navMeshAgent.isStopped &&
        velocity.sqrMagnitude > 0.04f;

    if (actuallyMoving)
        SetAnimation("isWalking");
    else
        SetAnimation("isIdle");
}


    // ---------------------------------------------------------
    // REGISTRATION
    // ---------------------------------------------------------

    private void OnDestroy()
    {
        if (NPCMovementManager.Instance != null)
        {
            NPCIdentity identity = GetComponent<NPCIdentity>();

            if (identity != null &&
                identity.npcIdentity != null &&
                !string.IsNullOrEmpty(identity.npcIdentity.GetNpcID))
            {
                NPCMovementManager.Instance.UnregisterAgent(
                    identity.npcIdentity.GetNpcID
                );
            }
        }
    }

    // ---------------------------------------------------------
    // MOVEMENT
    // ---------------------------------------------------------

    public void MoveTowards(
        Vector3 targetPosition,
        Quaternion? targetRotation = null,
        Action onArrival = null,
        bool requiresFollower = false)
    {
        if (navMeshAgent == null ||
            !navMeshAgent.enabled ||
            !navMeshAgent.isOnNavMesh)
        {
            return;
        }

        Vector3 validDestination = targetPosition;

        if (NavMesh.SamplePosition(
            targetPosition,
            out NavMeshHit hit,
            5.0f,
            NavMesh.AllAreas))
        {
            validDestination = hit.position;
        }

        pendingDestination = validDestination;
        pendingRotation = targetRotation;
        pendingOnArrival = onArrival;
        pendingRequiresFollower = requiresFollower;

        if (IsPaused)
        {
            hasPendingMove = true;
            return;
        }

        StopMovementCoroutine();

        isWaitingForFollower = false;
        hasPendingMove = false;

        navMeshAgent.isStopped = false;

        bool destinationAccepted =
            navMeshAgent.SetDestination(validDestination);

        if (destinationAccepted)
        {
            currentMovementCoroutine = StartCoroutine(
                CheckArrivalRoutine(
                    targetRotation,
                    onArrival,
                    requiresFollower
                )
            );

            SetAnimation("isWalking");
        }
        else
        {
            SetAnimation("isIdle");
        }
    }

    // ---------------------------------------------------------
    // ARRIVAL CHECK
    // ---------------------------------------------------------

    private IEnumerator CheckArrivalRoutine(
        Quaternion? targetRotation,
        Action onArrival,
        bool checkFollower)
    {
        yield return null;

        while (navMeshAgent != null &&
               navMeshAgent.enabled &&
               navMeshAgent.isOnNavMesh &&
               navMeshAgent.pathPending)
        {
            yield return null;
        }

        if (navMeshAgent == null ||
            !navMeshAgent.enabled ||
            !navMeshAgent.isOnNavMesh)
        {
            currentMovementCoroutine = null;
            yield break;
        }

        float maxDistSqr =
            maxFollowerDistance * maxFollowerDistance;

        float resumeDistSqr =
            resumeFollowerDistance * resumeFollowerDistance;

        while (navMeshAgent != null &&
               navMeshAgent.enabled &&
               navMeshAgent.isOnNavMesh &&
               navMeshAgent.hasPath &&
               navMeshAgent.pathStatus == NavMeshPathStatus.PathComplete)
        {
            if (IsPaused)
            {
                yield return null;
                continue;
            }

            if (checkFollower && player != null)
            {
                float sqrDistanceToPlayer =
                    (transform.position - player.position).sqrMagnitude;

                if (!isWaitingForFollower &&
                    sqrDistanceToPlayer > maxDistSqr)
                {
                    isWaitingForFollower = true;
                    navMeshAgent.isStopped = true;
                    navMeshAgent.velocity = Vector3.zero;

                    SetAnimation("isWaving");
                }
                else if (isWaitingForFollower &&
                         sqrDistanceToPlayer <= resumeDistSqr)
                {
                    isWaitingForFollower = false;
                    navMeshAgent.isStopped = false;

                    SetAnimation("isWalking");
                }

                if (isWaitingForFollower)
                {
                    Vector3 lookDir =
                        player.position - transform.position;

                    lookDir.y = 0f;

                    if (lookDir.sqrMagnitude > 0.001f)
                    {
                        Quaternion desiredRot =
                            Quaternion.LookRotation(lookDir);

                        transform.rotation = Quaternion.Slerp(
                            transform.rotation,
                            desiredRot,
                            Time.deltaTime * rotationSpeed
                        );
                    }

                    yield return null;
                    continue;
                }
            }

            if (!navMeshAgent.pathPending &&
                navMeshAgent.remainingDistance <=
                navMeshAgent.stoppingDistance + 0.1f &&
                navMeshAgent.velocity.sqrMagnitude < 0.04f)
            {
                break;
            }

            yield return null;
        }

        if (navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
            isWaitingForFollower = false;

            string npcID = GetComponent<NPCIdentity>()?.npcIdentity?.GetNpcID;
            Debug.Log($"[NPCAgent] Arrived at destination. Triggering Quest Action for NPC ID: {npcID}");

            GameEvents.TriggerQuestAction(GoalType.Guide, npcID, 1);

            onArrival?.Invoke();

            if (targetRotation.HasValue)
            {
                yield return StartCoroutine(
                    RotateTowardsRoutine(targetRotation.Value)
                );
            }

            SetAnimation("isIdle");

            currentMovementCoroutine = null;
        }
        else
        {
            currentMovementCoroutine = null;
        }
    }

    // ---------------------------------------------------------
    // ROTATION
    // ---------------------------------------------------------

    private IEnumerator RotateTowardsRoutine(
        Quaternion targetRotation)
    {
        Vector3 forward = targetRotation * Vector3.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude < 0.001f)
            yield break;

        Quaternion desiredRotation =
            Quaternion.LookRotation(forward);

        navMeshAgent.updateRotation = false;

        while (Quaternion.Angle(
            transform.rotation,
            desiredRotation) > 0.5f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                Time.deltaTime * rotationSpeed
            );

            yield return null;
        }

        transform.rotation = desiredRotation;
        navMeshAgent.updateRotation = true;
        currentRotationCoroutine = null;
    }

    // ---------------------------------------------------------
    // PAUSE / RESUME
    // ---------------------------------------------------------

    public void Pause()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        SetAnimation("isIdle");

        if (navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh)
        {
            if (navMeshAgent.hasPath || navMeshAgent.pathPending)
            {
                hasPendingMove = true;
            }

            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
        }

        StopMovementCoroutine();
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;

        if (currentRotationCoroutine != null)
        {
            StopCoroutine(currentRotationCoroutine);
            currentRotationCoroutine = null;
        }

        if (navMeshAgent != null && navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.updateRotation = true;
            navMeshAgent.isStopped = false;

            if (hasPendingMove)
            {
                hasPendingMove = false;
                originalRotationBeforeInteraction = null;

                MoveTowards(
                    pendingDestination,
                    pendingRotation,
                    pendingOnArrival,
                    pendingRequiresFollower
                );
            }
            else if (navMeshAgent.hasPath)
            {
                originalRotationBeforeInteraction = null;
                SetAnimation("isWalking");
            }
            else
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.velocity = Vector3.zero;

                if (originalRotationBeforeInteraction.HasValue)
                {
                    currentRotationCoroutine = StartCoroutine(ResumeAndRotateBackRoutine(originalRotationBeforeInteraction.Value));
                    originalRotationBeforeInteraction = null;
                }
                else
                {
                    SetAnimation("isIdle");
                }
            }
        }
    }

    // ---------------------------------------------------------
    // STOP MOVEMENT
    // ---------------------------------------------------------

    public void Stop()
    {
        hasPendingMove = false;
        pendingOnArrival = null;
        pendingRotation = null;
        pendingRequiresFollower = false;
        isWaitingForFollower = false;

        StopMovementCoroutine();

        if (navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
        }

        SetAnimation("isIdle");
    }

    private void StopMovementCoroutine()
    {
        if (currentMovementCoroutine != null)
        {
            StopCoroutine(currentMovementCoroutine);
            currentMovementCoroutine = null;
        }

        if (navMeshAgent != null)
        {
            navMeshAgent.updateRotation = true;
        }
    }

    // ---------------------------------------------------------
    // SAVE DATA
    // ---------------------------------------------------------

    public NPCDataSaveState GetSaveData()
    {
        NPCIdentity identity = GetComponent<NPCIdentity>();

        if (identity == null || identity.npcIdentity == null)
            return null;

        string npcID = identity.npcIdentity.GetNpcID;

        if (string.IsNullOrEmpty(npcID))
            return null;

        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;

        Vector3 dest =
            (navMeshAgent != null && navMeshAgent.hasPath)
            ? navMeshAgent.destination
            : pos;

        NPCDataSaveState data = new NPCDataSaveState
        {
            npcID = npcID,
            hasActiveMove =
                navMeshAgent != null && navMeshAgent.hasPath,

            pX = pos.x,
            pY = pos.y,
            pZ = pos.z,

            rX = rot.x,
            rY = rot.y,
            rZ = rot.z,
            rW = rot.w,

            destX = dest.x,
            destY = dest.y,
            destZ = dest.z,

            isPaused = IsPaused,
            isWaitingForFollower = isWaitingForFollower,
            hasPendingMove = hasPendingMove,

            pendingDestX = pendingDestination.x,
            pendingDestY = pendingDestination.y,
            pendingDestZ = pendingDestination.z,

            pendingRequiresFollower = pendingRequiresFollower,
            hasPendingRotation = pendingRotation.HasValue
        };

        if (pendingRotation.HasValue)
        {
            data.pendingRotX = pendingRotation.Value.x;
            data.pendingRotY = pendingRotation.Value.y;
            data.pendingRotZ = pendingRotation.Value.z;
            data.pendingRotW = pendingRotation.Value.w;
        }

        return data;
    }

    // ---------------------------------------------------------
    // LOAD DATA
    // ---------------------------------------------------------

    public void LoadFromSaveData(NPCDataSaveState data)
    {
        if (data == null)
            return;

        Stop();

        Vector3 position = new Vector3(
            data.pX,
            data.pY,
            data.pZ
        );

        Quaternion rotation = new Quaternion(
            data.rX,
            data.rY,
            data.rZ,
            data.rW
        );

        if (navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.Warp(position);
        }
        else
        {
            transform.position = position;
        }

        transform.rotation = rotation;

        IsPaused = data.isPaused;
        isWaitingForFollower = data.isWaitingForFollower;
        hasPendingMove = data.hasPendingMove;

        pendingDestination = new Vector3(
            data.pendingDestX,
            data.pendingDestY,
            data.pendingDestZ
        );

        pendingRequiresFollower = data.pendingRequiresFollower;

        if (data.hasPendingRotation)
        {
            pendingRotation = new Quaternion(
                data.pendingRotX,
                data.pendingRotY,
                data.pendingRotZ,
                data.pendingRotW
            );
        }
        else
        {
            pendingRotation = null;
        }

        if (!IsPaused)
        {
            if (data.hasActiveMove)
            {
                MoveTowards(
                    new Vector3(data.destX, data.destY, data.destZ),
                    pendingRotation,
                    null,
                    pendingRequiresFollower
                );
            }
            else if (hasPendingMove)
            {
                MoveTowards(
                    pendingDestination,
                    pendingRotation,
                    pendingOnArrival,
                    pendingRequiresFollower
                );
            }
            else
            {
                SetAnimation(
                    isWaitingForFollower ? "isWaving" : "isIdle"
                );
            }
        }
    }

    // ---------------------------------------------------------
    // ANIMATION PARAMETERS
    // ---------------------------------------------------------

    public void SetAnimation(string animation)
    {
        if (npcAnimator == null)
            return;

        bool stateChanged = currentAnimationState != animation;

        if (stateChanged)
        {
            Debug.Log(
                $"[NPCAgent: {name}] Changing animation to: {animation}"
            );

            currentAnimationState = animation;
        }

        // Keep all three Animator bools synchronized.
        // This prevents more than one animation bool from
        // remaining enabled at the same time.
        npcAnimator.SetBool("isIdle", animation == "isIdle");
        npcAnimator.SetBool("isWalking", animation == "isWalking");
        npcAnimator.SetBool("isWaving", animation == "isWaving");
    }

    public void FaceTarget(Transform targetTransform)
    {
        if (targetTransform == null) return;

        if (!IsPaused)
        {
            originalRotationBeforeInteraction = transform.rotation;
        }

        Pause();

        if (currentRotationCoroutine != null)
        {
            StopCoroutine(currentRotationCoroutine);
        }

        Vector3 lookDir = targetTransform.position - transform.position;
        lookDir.y = 0f;

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            currentRotationCoroutine = StartCoroutine(RotateTowardsRoutine(targetRotation));
        }
    }

    private IEnumerator ResumeAndRotateBackRoutine(Quaternion targetRotation)
    {
        yield return StartCoroutine(RotateTowardsRoutine(targetRotation));
        SetAnimation("isIdle");
    }
}
