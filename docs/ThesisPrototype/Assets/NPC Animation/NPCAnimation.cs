
using UnityEngine;

public class NPCAnimation : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;

    [Header("Idle Animations - Assign All 5")]
    [SerializeField] private AnimationClip[] idleAnimations;

    [Header("Walk Animation")]
    [SerializeField] private AnimationClip walkAnimation;

    [SerializeField] private string walkStateName = "Walk";

    [Header("Wave Animation")]
    [SerializeField] private AnimationClip waveAnimation;

    [SerializeField] private string waveStateName = "Wave";

    [Header("Idle Settings")]
    [SerializeField] private float idleChangeMinTime = 5f;
    [SerializeField] private float idleChangeMaxTime = 10f;

    [Header("Animation Settings")]
    [SerializeField] private float crossFadeDuration = 0.2f;
    [SerializeField] private float movementThreshold = 0.01f;

    private Vector3 lastPosition;
    private float idleTimer;
    private float nextIdleChangeTime;

    private bool isWaving;
    private bool wasMoving;

    private string currentState;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();

            if (animator == null)
                animator = GetComponentInChildren<Animator>();
        }

        lastPosition = transform.position;
    }

    private void Start()
    {
        if (animator == null)
        {
            Debug.LogError(
                "NPCAnimation: No Animator found!",
                this
            );

            enabled = false;
            return;
        }

        if (idleAnimations == null ||
            idleAnimations.Length == 0)
        {
            Debug.LogError(
                "NPCAnimation: Assign your idle animations!",
                this
            );

            enabled = false;
            return;
        }

        PlayRandomIdle();
    }

    private void Update()
    {
        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;

        bool isMoving =
            movement.sqrMagnitude >
            movementThreshold * movementThreshold;

        lastPosition = transform.position;

        if (isWaving)
            return;

        if (isMoving)
        {
            idleTimer = 0f;

            if (!wasMoving)
                PlayWalk();

            wasMoving = true;
        }
        else
        {
            if (wasMoving)
            {
                PlayRandomIdle();
                idleTimer = 0f;
            }

            wasMoving = false;
            idleTimer += Time.deltaTime;

            if (idleTimer >= nextIdleChangeTime)
            {
                PlayRandomIdle();
            }
        }
    }

    private void PlayRandomIdle()
    {
        if (idleAnimations == null ||
            idleAnimations.Length == 0)
            return;

        AnimationClip clip = idleAnimations[
            Random.Range(0, idleAnimations.Length)
        ];

        if (clip == null)
            return;

        string stateName = GetReadableStateName(clip);

        PlayState(stateName);

        idleTimer = 0f;

        nextIdleChangeTime = Random.Range(
            idleChangeMinTime,
            Mathf.Max(idleChangeMinTime, idleChangeMaxTime)
        );
    }

    private void PlayWalk()
    {
        if (walkAnimation == null)
            return;

        string stateName = string.IsNullOrEmpty(walkStateName)
            ? GetReadableStateName(walkAnimation)
            : walkStateName;

        PlayState(stateName);
    }

    public void PlayWave()
    {
        if (waveAnimation == null || animator == null)
            return;

        isWaving = true;

        string stateName = string.IsNullOrEmpty(waveStateName)
            ? GetReadableStateName(waveAnimation)
            : waveStateName;

        PlayState(stateName);
    }

    public void FinishWave()
    {
        if (!isWaving)
            return;

        isWaving = false;
        wasMoving = false;

        PlayRandomIdle();
    }

    private string GetReadableStateName(AnimationClip clip)
    {
        string clipName = clip.name;

        int separatorIndex = clipName.LastIndexOf('|');

        if (separatorIndex >= 0)
        {
            clipName = clipName.Substring(separatorIndex + 1);
        }

        return clipName;
    }

    private void PlayState(string stateName)
    {
        if (animator == null || string.IsNullOrEmpty(stateName))
            return;

        int stateHash = Animator.StringToHash(stateName);

        if (!animator.HasState(0, stateHash))
        {
            Debug.LogWarning(
                "NPCAnimation: Animator state '" +
                stateName +
                "' was not found. Check the state name.",
                this
            );

            return;
        }

        if (currentState == stateName)
            return;

        animator.CrossFade(
            stateHash,
            crossFadeDuration
        );

        currentState = stateName;
    }
}
