using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class DogBehaviour : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float detectionRadius = 150f;
    [SerializeField] private float targetReachedDistance = 2f;
    [SerializeField] private float maxPlayerFollowDistance = 15f;
    [SerializeField] private float wanderRadius = 6f;
    [SerializeField] private float wanderInterval = 4f;
    [SerializeField] private float maxIdleTimeBeforeInactive = 30f;
    [SerializeField] private float barkDuration = 5f;
    [SerializeField] private float sniffDuration = 3f;
    [SerializeField] private float followCooldown = 10f;

    [Header("Speeds")]
    [SerializeField] private float walkingSpeed = 5f;
    [SerializeField] private float runningSpeed = 25f;

    [Header("References")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Animator dogAnimation;
    [SerializeField] private GameObject activeDogModel;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip barkSound;
    public Transform player;

    public bool IsInactive { get; private set; } = true;
    public bool IsWandering { get; private set; }
    public bool IsTracking { get; private set; }
    public bool IsBarking { get; private set; }
    public bool IsWaitingForPlayer { get; private set; }

    public Transform CurrentTargetMob { get; private set; }

    public bool IsPlayerTooFar => player != null && Vector3.Distance(transform.position, player.position) > maxPlayerFollowDistance;
    public bool IsTargetInRange => CurrentTargetMob != null && Vector3.Distance(transform.position, CurrentTargetMob.position) <= targetReachedDistance;
    public bool HasTarget => CurrentTargetMob != null && CurrentTargetMob.gameObject.activeInHierarchy;

    private float idleTimer = 0f;
    private float wanderTimer = 0f;
    private float barkTimer = 0f;

    private void Start()
    {
        if (dogAnimation == null) dogAnimation = GetComponentInChildren<Animator>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null) Debug.LogError("Player reference is not set in DogCompanionBehaviour.");
    }

    public void SummonDog()
    {
        if (player == null) return;
        WaterfallAnnouncer.Instance?.Announce("Dog has been summoned. Press T to command it to track.");

        Vector3 spawnPos = player.position + player.forward * 2f;
        if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
        }
        else
        {
            transform.position = player.position;
        }

        SetDogActiveState(true);
        IsInactive = false;
        idleTimer = 0f;
        Debug.Log("Dog summoned and set to active.");
    }

    public void DismissDog()
    {
        StopMoving();
        SetDogActiveState(false);
        IsInactive = true;
        CurrentTargetMob = null;
        Debug.Log("Dog dismissed to inactive state.");
        WaterfallAnnouncer.Instance?.Announce("Dog is idle for too long. Dog has been dismissed");
    }

    public void StartWandering()
    {
        if (!IsWandering && !IsInactive)
        {
            wanderTimer = wanderInterval;
            StartCoroutine(WanderRoutine());
        }
    }

    public void StartTracking()
    {
        if (IsTracking || IsInactive || IsBarking) return;

        PlaySound(barkSound);

        if (!HasTarget)
        {
            FindNearestMob();
        }

        if (HasTarget)
        {
            StopMoving();
            StartCoroutine(TrackingRoutine());
        }
        else
        {
            Debug.Log("Command given to track, but no target Boar found within range.");
        }
    }

    public void StartBarking()
    {
        if (!IsBarking && !IsInactive)
        {
            StartCoroutine(BarkingRoutine());
        }
    }

    public void StopMoving()
    {
        navAgent.ResetPath();
        StopAllCoroutines();
        IsWandering = false;
        IsTracking = false;
        IsBarking = false;
        IsWaitingForPlayer = false;
    }

    private IEnumerator WanderRoutine()
    {
        IsWandering = true;
        navAgent.speed = walkingSpeed;

        while (IsWandering && !IsInactive)
        {
            idleTimer += Time.deltaTime;
            if (idleTimer >= maxIdleTimeBeforeInactive)
            {
                DismissDog();
                yield break;
            }

            if (HasTarget)
            {
                IsWandering = false;
                yield break;
            }

            wanderTimer += Time.deltaTime;
            if (wanderTimer >= wanderInterval)
            {
                wanderTimer = 0f;
                Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
                Vector3 randomPos = player.position + new Vector3(randomCircle.x, 0, randomCircle.y);

                if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
                {
                    navAgent.SetDestination(hit.position);
                }
            }

            yield return null;
        }
    }

    private IEnumerator TrackingRoutine()
    {
        if (IsBarking)
        {
            yield break;
        }

        PlaySound(barkSound);

        IsTracking = true;

        idleTimer = 0f;

        navAgent.speed = walkingSpeed;
        float sniffTimer = 0f;
        float localWanderTimer = 0f;
        float localWanderInterval = 1.2f;

        while (sniffTimer < sniffDuration && HasTarget && !IsInactive)
        {
            sniffTimer += Time.deltaTime;
            localWanderTimer += Time.deltaTime;

            if (localWanderTimer >= localWanderInterval)
            {
                localWanderTimer = 0f;
                Vector2 randomCircle = Random.insideUnitCircle * 3f;
                Vector3 randomPos = transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

                if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                {
                    navAgent.SetDestination(hit.position);
                }
            }

            yield return null;
        }

        if (!HasTarget || IsInactive || IsTargetDead())
        {
            WaterfallAnnouncer.Instance?.Announce("Dog lost the target or target is dead. Returning to wandering.");
            IsTracking = false;
            CurrentTargetMob = null;
            StartWandering();
            yield break;
        }

        navAgent.speed = runningSpeed;

        while (HasTarget && !IsInactive)
        {
            if (IsPlayerTooFar)
            {
                IsWaitingForPlayer = true;
                navAgent.isStopped = true;

                float waitTimer = 0f;

                while (IsPlayerTooFar && HasTarget && !IsInactive)
                {
                    waitTimer += Time.deltaTime;
                    if (waitTimer >= followCooldown)
                    {
                        Debug.Log("Player took too long to follow. Dog is despawning.");
                        DismissDog();
                        yield break;
                    }
                    yield return null;
                }

                IsWaitingForPlayer = false;
                navAgent.isStopped = false;
            }

            navAgent.SetDestination(CurrentTargetMob.position);

            if (IsTargetInRange)
            {
                navAgent.ResetPath();
                IsTracking = false;

                StartBarking();
                yield break;
            }

            yield return null;
        }

        IsTracking = false;
        StartWandering();
    }

    private IEnumerator BarkingRoutine()
    {
        IsBarking = true;
        navAgent.ResetPath();
        navAgent.isStopped = true;

        barkTimer = 0f;
        while (barkTimer < barkDuration && HasTarget && !IsInactive)
        {
            FaceTarget(CurrentTargetMob.position);
            PlaySound(barkSound);
            barkTimer += Time.deltaTime;
            yield return null;
        }

        navAgent.isStopped = false;
        IsBarking = false;
        CurrentTargetMob = null;
        StartWandering();
    }

    private bool FindNearestMob()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        Transform closest = null;
        float minDistance = Mathf.Infinity;

        foreach (var hit in hits)
        {
            BoarBehaviour boar = hit.GetComponentInParent<BoarBehaviour>();
            if (boar != null && !boar.IsDead)
            {
                float dist = Vector3.Distance(transform.position, boar.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closest = boar.transform;
                }
            }
        }

        if (closest != null)
        {
            WaterfallAnnouncer.Instance?.Announce("Dog has found a target");
            CurrentTargetMob = closest;
            return true;
        }
        WaterfallAnnouncer.Instance?.Announce("Dog could not find any target within range");
        return false;
    }

    private void FaceTarget(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
    }

    public void SetDogActiveState(bool isActive)
    {
        if (activeDogModel != null)
        {
            activeDogModel.SetActive(isActive);
        }
        navAgent.enabled = isActive;
        enabled = isActive;
    }

    private bool IsTargetDead()
    {
        if (CurrentTargetMob == null || !CurrentTargetMob.gameObject.activeInHierarchy)
            return true;

        BoarBehaviour boar = CurrentTargetMob.GetComponentInParent<BoarBehaviour>();
        if (boar != null && boar.IsDead)
            return true;

        return false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            float sfxVolume = SettingsManager.GetSFXVolume();
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }
}
