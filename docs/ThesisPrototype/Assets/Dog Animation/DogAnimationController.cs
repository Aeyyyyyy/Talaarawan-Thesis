
using UnityEngine;
using UnityEngine.AI;

public class DogAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DogBehaviour dogBehaviour;
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Animator animator;

    [Header("Animator State Names")]
    [SerializeField] private string idleState = "Idle 1";
    [SerializeField] private string eatingState = "Eating";
    [SerializeField] private string walkState = "Walk";
    [SerializeField] private string runState = "Run";
    [SerializeField] private string barkState = "Bark";

    [Header("Movement")]
    [SerializeField] private float movementThreshold = 0.1f;
    [SerializeField] private float runSpeedThreshold = 7f;

    [Header("Idle Variations")]
    [SerializeField] private float minIdleDelay = 4f;
    [SerializeField] private float maxIdleDelay = 8f;
    [Range(0f, 1f)]
    [SerializeField] private float eatingChance = 0.3f;

    private string currentState = "";
    private float idleTimer;
    private float nextIdleDelay;

    private void Awake()
    {
        if (dogBehaviour == null)
            dogBehaviour = GetComponentInParent<DogBehaviour>();

        if (navAgent == null)
            navAgent = GetComponentInParent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        nextIdleDelay = Random.Range(minIdleDelay, maxIdleDelay);
    }

    private void Update()
    {
        if (dogBehaviour == null || animator == null)
            return;

        if (dogBehaviour.IsInactive || !animator.isActiveAndEnabled)
            return;

        // Barking takes priority over all other animations.
        if (dogBehaviour.IsBarking)
        {
            idleTimer = 0f;
            PlayAnimation(barkState);
            return;
        }

        float speed = 0f;

        if (navAgent != null &&
            navAgent.enabled &&
            navAgent.isOnNavMesh &&
            !navAgent.isStopped)
        {
            speed = navAgent.velocity.magnitude;
        }

        // Walking or running.
        if (speed > movementThreshold)
        {
            idleTimer = 0f;

            if (speed >= runSpeedThreshold)
                PlayAnimation(runState);
            else
                PlayAnimation(walkState);

            return;
        }

        // Dog is stationary.
        idleTimer += Time.deltaTime;

        // Keep the current idle animation until the next idle variation.
        if (currentState == idleState || currentState == eatingState)
        {
            if (idleTimer < nextIdleDelay)
                return;
        }

        idleTimer = 0f;
        nextIdleDelay = Random.Range(minIdleDelay, maxIdleDelay);

        // Occasionally eat; otherwise return to normal idle.
        if (Random.value < eatingChance)
            PlayAnimation(eatingState);
        else
            PlayAnimation(idleState);
    }

    private void PlayAnimation(string stateName)
    {
        int hash = Animator.StringToHash(stateName);

        if (!animator.HasState(0, hash))
        {
            Debug.LogError(
                "Dog Animator state not found: " + stateName,
                animator
            );
            return;
        }

        if (currentState == stateName)
            return;

        animator.CrossFadeInFixedTime(hash, 0.15f);
        currentState = stateName;
    }
}
