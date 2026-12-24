
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class BackgroundNPCAgent : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    private Animator npcAnimator;

    private Coroutine idleCoroutine;
    private Coroutine waveCoroutine;

    [Header("Animator")]
    [SerializeField] private Animator animatorOverride;
    [SerializeField] private float animationFade = 0.1f;
    [SerializeField] private float minIdleDuration = 4f;
    [SerializeField] private float maxIdleDuration = 8f;
    [SerializeField] private float waveDuration = 2f;

    [Header("Ground Positioning")]
    [SerializeField] private bool snapToNavMeshOnStart = true;
    [SerializeField] private float navMeshSnapRadius = 3f;
    [SerializeField] private float agentBaseOffset = 0f;

    [Header("Movement")]
    [SerializeField] private float destinationSampleRadius = 3f;
    [SerializeField] private float rotationSpeed = 5f;

    private bool isWaving;
    private int currentAnimationHash;

    private readonly int idle1Hash =
        Animator.StringToHash("Idle 1");

    private readonly int idle2Hash =
        Animator.StringToHash("Idle 2");

    private readonly int walkHash =
        Animator.StringToHash("Walk");

    private readonly int waveHash =
        Animator.StringToHash("Wave");

    public bool IsWaving => isWaving;

    public bool IsMoving
    {
        get
        {
            if (navMeshAgent == null ||
                !navMeshAgent.enabled ||
                !navMeshAgent.isOnNavMesh ||
                navMeshAgent.isStopped)
            {
                return false;
            }

            if (navMeshAgent.pathPending)
                return true;

            if (!navMeshAgent.hasPath)
                return false;

            return navMeshAgent.remainingDistance >
                   navMeshAgent.stoppingDistance + 0.1f;
        }
    }

    public bool IsOnNavMesh =>
        navMeshAgent != null &&
        navMeshAgent.enabled &&
        navMeshAgent.isOnNavMesh;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        npcAnimator = animatorOverride != null
            ? animatorOverride
            : GetComponentInChildren<Animator>();

        if (npcAnimator != null)
        {
            // The NavMeshAgent controls movement.
            npcAnimator.applyRootMotion = false;
        }

        if (navMeshAgent != null)
        {
            navMeshAgent.updatePosition = true;
            navMeshAgent.updateRotation = true;
            navMeshAgent.baseOffset = agentBaseOffset;
        }
    }

    private void Start()
    {
        if (navMeshAgent == null || !navMeshAgent.enabled)
            return;

        if (snapToNavMeshOnStart)
        {
            Vector3 startingPosition = transform.position;

            if (NavMesh.SamplePosition(
                startingPosition,
                out NavMeshHit hit,
                navMeshSnapRadius,
                NavMesh.AllAreas))
            {
                // Warp synchronizes the agent with the NavMesh.
                if (!navMeshAgent.isOnNavMesh)
                {
                    navMeshAgent.Warp(hit.position);
                }
                else
                {
                    navMeshAgent.Warp(hit.position);
                }
            }
            else
            {
                Debug.LogWarning(
                    "[BackgroundNPCAgent] No NavMesh found near " +
                    gameObject.name +
                    ". Check the NPC position and baked NavMesh.",
                    this);
            }
        }

        if (navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = false;
        }

        PlayRandomIdle();
    }

    private void Update()
    {
        if (npcAnimator == null ||
            !npcAnimator.isActiveAndEnabled)
        {
            return;
        }

        if (isWaving)
            return;

        if (IsMoving)
        {
            StopIdleCoroutine();
            ForceAnimation(walkHash, "Walk");
        }
        else if (idleCoroutine == null)
        {
            PlayRandomIdle();
        }
    }

    private bool ForceAnimation(int stateHash, string stateName)
    {
        if (npcAnimator == null)
            return false;

        if (currentAnimationHash == stateHash)
            return true;

        int fullPathHash =
            Animator.StringToHash("Base Layer." + stateName);

        if (!npcAnimator.HasState(0, fullPathHash))
        {
            Debug.LogError(
                "[BackgroundNPCAgent] Animator state not found: " +
                "Base Layer." + stateName +
                ". Check the Animator state name.",
                this);

            return false;
        }

        if (animationFade > 0f)
        {
            npcAnimator.CrossFade(
                fullPathHash,
                animationFade,
                0,
                0f);
        }
        else
        {
            npcAnimator.Play(fullPathHash, 0, 0f);
        }

        currentAnimationHash = stateHash;
        return true;
    }

    private void PlayRandomIdle()
    {
        if (npcAnimator == null ||
            !npcAnimator.isActiveAndEnabled ||
            isWaving ||
            IsMoving)
        {
            return;
        }

        StopIdleCoroutine();

        int selectedIdle = Random.value < 0.5f
            ? idle1Hash
            : idle2Hash;

        string selectedState = selectedIdle == idle1Hash
            ? "Idle 1"
            : "Idle 2";

        ForceAnimation(selectedIdle, selectedState);

        idleCoroutine = StartCoroutine(IdleRoutine());
    }

    private IEnumerator IdleRoutine()
    {
        while (!isWaving && !IsMoving)
        {
            float duration = Random.Range(
                minIdleDuration,
                Mathf.Max(minIdleDuration, maxIdleDuration));

            yield return new WaitForSeconds(duration);

            if (isWaving || IsMoving)
                break;

            if (currentAnimationHash == idle1Hash)
            {
                ForceAnimation(idle2Hash, "Idle 2");
            }
            else
            {
                ForceAnimation(idle1Hash, "Idle 1");
            }
        }

        idleCoroutine = null;
    }

    private void StopIdleCoroutine()
    {
        if (idleCoroutine != null)
        {
            StopCoroutine(idleCoroutine);
            idleCoroutine = null;
        }
    }

    // Called by BackgroundNPCRoutine to walk to a destination.
    public bool MoveTo(Vector3 targetPosition)
    {
        if (navMeshAgent == null ||
            !navMeshAgent.enabled ||
            !navMeshAgent.isOnNavMesh)
        {
            Debug.LogWarning(
                "[BackgroundNPCAgent] Cannot move " +
                gameObject.name +
                ": agent is not on a NavMesh.",
                this);

            return false;
        }

        if (!NavMesh.SamplePosition(
            targetPosition,
            out NavMeshHit hit,
            destinationSampleRadius,
            NavMesh.AllAreas))
        {
            return false;
        }

        StopIdleCoroutine();

        navMeshAgent.isStopped = false;
        navMeshAgent.ResetPath();

        bool accepted = navMeshAgent.SetDestination(hit.position);

        if (!accepted)
        {
            navMeshAgent.isStopped = true;
            return false;
        }

        return true;
    }

    // Stop movement without disabling this background NPC.
    public void StopMoving()
    {
        if (navMeshAgent != null &&
            navMeshAgent.enabled &&
            navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
            navMeshAgent.ResetPath();
        }

        if (!isWaving)
        {
            currentAnimationHash = 0;
            PlayRandomIdle();
        }
    }

    // Optional: call this from another script to make the NPC wave.
    public void PlayWave()
    {
        if (npcAnimator == null ||
            !npcAnimator.isActiveAndEnabled ||
            isWaving)
        {
            return;
        }

        if (waveCoroutine != null)
        {
            StopCoroutine(waveCoroutine);
            waveCoroutine = null;
        }

        waveCoroutine = StartCoroutine(WaveRoutine());
    }

    private IEnumerator WaveRoutine()
    {
        isWaving = true;
        StopIdleCoroutine();

        bool waveStarted = ForceAnimation(waveHash, "Wave");

        if (waveStarted)
        {
            yield return new WaitForSeconds(waveDuration);
        }

        isWaving = false;
        waveCoroutine = null;
        currentAnimationHash = 0;

        if (IsMoving)
        {
            ForceAnimation(walkHash, "Walk");
        }
        else
        {
            PlayRandomIdle();
        }
    }

    // Optional: call this to face a particular direction.
    public void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(direction);
    }

    // Optional: retry ground/NavMesh positioning if needed.
    public bool SnapToNavMesh()
    {
        if (navMeshAgent == null ||
            !navMeshAgent.enabled)
        {
            return false;
        }

        if (!NavMesh.SamplePosition(
            transform.position,
            out NavMeshHit hit,
            navMeshSnapRadius,
            NavMesh.AllAreas))
        {
            return false;
        }

        return navMeshAgent.Warp(hit.position);
    }

    private void OnDisable()
    {
        StopIdleCoroutine();

        if (waveCoroutine != null)
        {
            StopCoroutine(waveCoroutine);
            waveCoroutine = null;
        }

        isWaving = false;
    }
}
