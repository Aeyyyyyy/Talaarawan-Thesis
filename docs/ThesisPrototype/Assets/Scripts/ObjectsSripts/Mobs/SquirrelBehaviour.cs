using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SquirrelBehaviour : MonoBehaviour
{
    public string squirrelID = "squirrel";
    public string spawnerID;

    [Header("Settings")]
    [SerializeField] private float detectionRadius = 12f;
    [SerializeField] private float fleeSpeed = 8f;
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float wanderRadius = 5f;
    [SerializeField] private float wanderInterval = 3f;
    [SerializeField] private float fleeDespawnDelay = 2.5f;
    [SerializeField] private string itemDrop = "item_meat";
    [SerializeField] private int itemDropAmount = 1;

    [Header("References")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private ParticleSystem deathEffect;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip squirrelSoundClip;
    private Transform player;

    [Header("Flee Recovery")]
    [SerializeField] private float fleeRepathInterval = 0.2f;
    [SerializeField] private float stuckThreshold = 0.6f;
    [SerializeField] private float fleeDistance = 20f;

    private float stuckTimer = 0f;
    private Vector3 lastPosition;
    private NavMeshPath fleePath;

    public bool IsDead { get; private set; } = false;
    private bool isFleeing = false;
    private float wanderTimer = 0f;
    private float fleeTimer = 0f;

    private void Start()
    {
        if (navAgent == null) navAgent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (!string.IsNullOrEmpty(squirrelID) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Register(squirrelID, transform);
        }

        StartCoroutine(SquirrelRoutine());
    }

    private IEnumerator SquirrelRoutine()
    {
        float fleePathUpdateTimer = 0f;

        if (navAgent == null)
            yield break;

        navAgent.autoRepath = true;
        navAgent.autoBraking = false;
        navAgent.stoppingDistance = 0f;

        fleePath = new NavMeshPath();
        lastPosition = transform.position;

        while (!IsDead)
        {
            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player")?.transform;
                yield return null;
                continue;
            }

            if (!navAgent.enabled || !navAgent.isOnNavMesh)
            {
                yield return null;
                continue;
            }

            float distToPlayer =
                Vector3.Distance(transform.position, player.position);
            if (!isFleeing && distToPlayer <= detectionRadius)
            {
                isFleeing = true;
                fleeTimer = 0f;
                stuckTimer = 0f;
                fleePathUpdateTimer = 0f;

                navAgent.isStopped = false;
                navAgent.speed = fleeSpeed;
                navAgent.acceleration = 1000f;
                navAgent.angularSpeed = 720f;

                UpdateFleeDestination();

                Debug.Log("Squirrel spotted player! Fleeing...");
            }

            if (isFleeing)
            {
                navAgent.isStopped = false;
                navAgent.speed = fleeSpeed;

                fleeTimer += Time.deltaTime;
                fleePathUpdateTimer += Time.deltaTime;
                if (fleePathUpdateTimer >= fleeRepathInterval)
                {
                    fleePathUpdateTimer = 0f;
                    UpdateFleeDestination();
                }

                float movement = Vector3.Distance(
                    transform.position, lastPosition);

                if (movement < 0.05f && !navAgent.pathPending)
                {
                    stuckTimer += Time.deltaTime;
                }
                else
                {
                    stuckTimer = 0f;
                }

                lastPosition = transform.position;

                if (stuckTimer >= stuckThreshold)
                {
                    stuckTimer = 0f;
                    UpdateFleeDestination();
                }

                if (fleeTimer >= fleeDespawnDelay)
                {
                    Debug.Log("Squirrel escaped and despawned.");
                    WaterfallAnnouncer.Instance?.Announce("The squirrel has escaped! You'll need a range weapon to catch it.");

                    GameEvents.TriggerSquirrelKilled(spawnerID);
                    Destroy(gameObject);
                    yield break;
                }
            }
            else
            {
                navAgent.speed = wanderSpeed;

                wanderTimer += Time.deltaTime;

                if (wanderTimer >= wanderInterval ||
                    (!navAgent.pathPending && !navAgent.hasPath))
                {
                    wanderTimer = 0f;

                    Vector2 randomCircle =
                        Random.insideUnitCircle * wanderRadius;

                    Vector3 randomPos = transform.position +
                        new Vector3(randomCircle.x, 0f, randomCircle.y);

                    if (NavMesh.SamplePosition(
                        randomPos, out NavMeshHit hit,
                        wanderRadius, NavMesh.AllAreas))
                    {
                        navAgent.isStopped = false;
                        navAgent.SetDestination(hit.position);
                    }
                }
            }

            yield return null;
        }
    }



    private void UpdateFleeDestination()
    {
        if (player == null || navAgent == null ||
            !navAgent.enabled || !navAgent.isOnNavMesh)
            return;

        Vector3 awayDirection =
            transform.position - player.position;

        awayDirection.y = 0f;

        if (awayDirection.sqrMagnitude < 0.01f)
        {
            awayDirection = transform.forward;
        }

        awayDirection.Normalize();

        float[] angles = { 0f, 35f, -35f, 70f, -70f, 120f, -120f, 180f };

        foreach (float angle in angles)
        {
            Vector3 direction =
                Quaternion.Euler(0f, angle, 0f) * awayDirection;

            Vector3 target =
                transform.position + direction * fleeDistance;

            if (!NavMesh.SamplePosition(
                target, out NavMeshHit hit,
                fleeDistance * 0.5f, NavMesh.AllAreas))
            {
                continue;
            }

            if (!navAgent.CalculatePath(hit.position, fleePath))
                continue;

            if (fleePath.status != NavMeshPathStatus.PathComplete)
                continue;

            navAgent.isStopped = false;

            if (navAgent.SetPath(fleePath))
            {
                return;
            }
        }

        Vector3 fallback = transform.position + awayDirection * 3f;

        if (NavMesh.SamplePosition(
            fallback, out NavMeshHit fallbackHit,
            6f, NavMesh.AllAreas))
        {
            navAgent.isStopped = false;
            navAgent.SetDestination(fallbackHit.position);
        }
    }

    public void Die()
    {
        if (IsDead) return;

        IsDead = true;
        navAgent.ResetPath();
        navAgent.enabled = false;
        StopAllCoroutines();
        GameEvents.TriggerSquirrelKilled(spawnerID);
        GameEvents.TriggerQuestAction(GoalType.Kill, squirrelID);
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        Instantiate(deathEffect, transform.position, deathEffect.transform.rotation, transform);
        if (squirrelSoundClip != null)
        {
            PlaySound(squirrelSoundClip);
        }

        if (!string.IsNullOrEmpty(squirrelID) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Unregister(squirrelID, transform);
        }

        Debug.Log("Squirrel was hit and killed by a ranged weapon!");
    }

    public void Harvest()
    {
        if (IsDead)
        {
            if (InventoryManager.Instance.AddItem(itemDrop, itemDropAmount))
            {
                WaterfallAnnouncer.Instance?.Announce($"Harvested {itemDropAmount} meat.");
                Destroy(gameObject);
            }
        }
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
