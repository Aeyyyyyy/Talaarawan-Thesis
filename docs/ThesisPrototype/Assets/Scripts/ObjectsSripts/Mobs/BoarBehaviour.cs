using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class BoarBehaviour : MonoBehaviour
{
    public string spawnPointID;

    [Header("Attributes")]
    [SerializeField] private Attribute health;
    [SerializeField] private Attribute stamina;
    [SerializeField] private string itemDrop;
    [SerializeField] private int itemDropQuantity = 5;
    [SerializeField] private string boarID = "boar";

    [Header("Settings")]
    [SerializeField] private float fleeHealthThreshold = 20f;
    [SerializeField] private float hostileRadius = 15f;
    [SerializeField] private float attackRadius = 2.5f;
    [SerializeField] private float chargeRadius = 3.5f;
    [SerializeField] private float PlayerChaseDistance = 20f;
    [SerializeField] private float chargeWindupTime = 1.5f;
    [SerializeField] private float chargeSpeed = 12f;
    [SerializeField] private float staminaDrainRate = 30f;
    [SerializeField] private float walkingSpeed = 5f;
    [SerializeField] private float runningSpeed = 8f;
    [SerializeField] private float attackWindupTime = 0.6f;
    [SerializeField] private float attackCooldownTime = 2f;
    [SerializeField] private float chargeCooldownTime = 2f;
    [SerializeField] private float chargeOverhead = 12f;
    [SerializeField] private float chargeDamage = 25f;
    [SerializeField] private float meeleeDamage = 10f;
    [SerializeField] private float poisonDeathDelay = 5f;

    [Header("Death Effects")]
    [SerializeField] private GameObject smokeEffectPrefab;
    [SerializeField] private float tiltAngle = 90f;
    [SerializeField] private float tiltDuration = 0.5f;

    private float lastChargeTime = -999f;
    private float lastAttackTime = -999f;

    [Header("References")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Animator boarAnimation;
    [SerializeField] private GameObject aliveBoarModel;
    [SerializeField] private GameObject deadBoarModel;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathSoundEffect;
    [SerializeField] private AudioClip attackedSoundEffect;

    public Transform player;

    public bool IsDead { get; private set; }
    public bool IsWandering { get; private set; }
    public bool IsCharging { get; private set; }
    public bool IsExhausted { get; private set; }
    public bool IsFleeing { get; private set; }
    public bool IsChasing { get; private set; }
    public bool IsAttacking { get; private set; }
    public bool IsInAgro { get; private set; }

    public bool CanCharge => Vector3.Distance(transform.position, player.position) <= hostileRadius
                         && IsCharging == false
                         && Time.time >= lastChargeTime + chargeCooldownTime;
    public bool CanAttack => Time.time >= lastAttackTime + attackCooldownTime && IsCharging == false;

    private bool isPoisoned = false;


    private void Start()
    {
        health.Initialize();
        stamina.Initialize();

        health.CurrentValue = health.MaxValue;
        stamina.CurrentValue = stamina.MaxValue;

        if (boarAnimation == null) boarAnimation = GetComponentInChildren<Animator>();
        if (player == null) player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null) Debug.LogError("Player reference is not set in BoarBehaviour.");

        BoarAliveState(!IsDead);

        if (!string.IsNullOrEmpty(boarID) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Register(boarID, transform);
        }

        StartWandering();
    }
    public bool IsLowHealth => health.CurrentValue <= fleeHealthThreshold;
    public bool IsStaminaEmpty => stamina.CurrentValue <= 0;
    public bool IsPlayerInMeleeRange => Vector3.Distance(transform.position, player.position) <= attackRadius;
    public bool IsPlayerInChargeRange => Vector3.Distance(transform.position, player.position) <= hostileRadius;
    public bool IsPlayerTooFar => Vector3.Distance(transform.position, player.position) > PlayerChaseDistance;
    public void StartWandering()
    {
        Debug.Log("StartWandering called");
        if (!IsWandering) StartCoroutine(WanderRoutine());
    }

    public void StartCharge()
    {
        Debug.Log("StartCharge called");
        if (!IsCharging) StartCoroutine(ChargeRoutine());
    }

    public void StartStun()
    {
        Debug.Log("StartStun called");
        if (!IsExhausted) StartCoroutine(ExhaustedRoutine());
    }

    public void StartFleeing()
    {
        Debug.Log("StartFleeing called");
        if (!IsFleeing) StartCoroutine(FleeRoutine());
    }

    public void StartChasing()
    {
        Debug.Log("StartChasing called");
        if (!IsChasing) StartCoroutine(ChaseRoutine());
    }

    public void MeeleeAttack()
    {
        Debug.Log("MeeleeAttack called");
        if (!IsAttacking) StartCoroutine(MeeleeAttackRoutine());

    }

    public void TakeDamage(float dmg, bool poisoned = false)
    {
        if (IsDead) return;
        health.CurrentValue -= dmg;
        Debug.Log($"Boar took {dmg} damage. Current health: {health.CurrentValue}");
        WaterfallAnnouncer.Instance?.Announce($"Boar took {dmg} damage. Current health: {health.CurrentValue}");
        PlaySound(attackedSoundEffect);
        if (poisoned && !isPoisoned)
        {
            isPoisoned = true;
            Debug.Log("Boar is poisoned!");
            WaterfallAnnouncer.Instance?.Announce("Boar is poisoned!");
            StartCoroutine(PoisonDeathRoutine());
        }
        if (health.CurrentValue <= 0) Die();
    }

    public void StopMoving()
    {
        navAgent.ResetPath();
        StopAllCoroutines();
        IsCharging = false;
        IsWandering = false;
        IsChasing = false;
    }
    private IEnumerator WanderRoutine()
    {
        IsWandering = true;
        SetAnimation("isWalking");

        float pauseTimer = Random.Range(2f, 5f);
        float elapsed = 0f;
        while (elapsed < pauseTimer)
        {
            if (Vector3.Distance(transform.position, player.position) <= hostileRadius)
            {
                IsInAgro = true;
                break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (Vector3.Distance(transform.position, player.position) > hostileRadius)
        {
            Vector3 randomDest = transform.position + Random.insideUnitSphere * 15f;
            if (NavMesh.SamplePosition(randomDest, out NavMeshHit hit, 15f, NavMesh.AllAreas))
            {
                navAgent.speed = 2f;
                navAgent.SetDestination(hit.position);

                while (!navAgent.pathPending && navAgent.remainingDistance > navAgent.stoppingDistance + 0.1f)
                {
                    if (Vector3.Distance(transform.position, player.position) <= hostileRadius)
                    {
                        Debug.Log("Player entered hostile zone! Force breaking wander.");
                        IsInAgro = true;
                        IsWandering = false;
                        break;
                    }
                    yield return null;
                }
            }
        }

        if (Vector3.Distance(transform.position, player.position) <= hostileRadius)
        {
            navAgent.ResetPath();
        }

        SetAnimation("isIdle");
        IsWandering = false;
    }

    private IEnumerator ChargeRoutine()
    {
        IsCharging = true;
        IsInAgro = true;
        navAgent.ResetPath();
        SetAnimation("isCharging");

        float timer = 0;
        while (timer < chargeWindupTime)
        {
            FaceTarget(player.position);
            timer += Time.deltaTime;
            yield return null;
        }

        Vector3 targetDirection = (player.position - transform.position).normalized;
        targetDirection.y = 0;

        navAgent.speed = chargeSpeed;
        navAgent.acceleration = 100f;

        float finalChargeDistance = Mathf.Max(Vector3.Distance(transform.position, player.position) + 4f, chargeOverhead);
        Vector3 chargeTarget = transform.position + (targetDirection * finalChargeDistance);
        navAgent.SetDestination(chargeTarget);

        bool hasHitPlayer = false;
        float chargeDurationTimer = 0f;
        float maxChargeTime = 1.2f;

        SetAnimation("isRunning");

        while (chargeDurationTimer < maxChargeTime)
        {
            chargeDurationTimer += Time.deltaTime;
            stamina.CurrentValue -= staminaDrainRate * Time.deltaTime;
            if (stamina.CurrentValue <= 0) break;

            if (!hasHitPlayer && Vector3.Distance(transform.position, player.position) <= chargeRadius)
            {
                player.GetComponent<PlayerAttribute>()?.TakeDamage(chargeDamage, transform.position);
                hasHitPlayer = true;

                navAgent.SetDestination(transform.position + (targetDirection * 3f));
            }

            yield return null;
        }

        lastChargeTime = Time.time;

        navAgent.ResetPath();
        navAgent.velocity = Vector3.zero;
        navAgent.speed = walkingSpeed;
        navAgent.acceleration = 8f;

        navAgent.isStopped = true;
        yield return new WaitForSeconds(0.2f);
        navAgent.isStopped = false;

        IsCharging = false;
    }

    private IEnumerator ChaseRoutine()
    {
        IsChasing = true;
        IsInAgro = true;
        SetAnimation("isRunning");
        navAgent.speed = runningSpeed;

        while (player != null)
        {
            if (CanCharge)
            {
                IsChasing = false;
                break;
            }

            if (IsPlayerInMeleeRange || Vector3.Distance(transform.position, player.position) <= chargeRadius)
            {
                IsChasing = false;
                break;
            }

            if (IsPlayerTooFar)
            {
                IsChasing = false;
                IsInAgro = false;
                break;
            }

            navAgent.SetDestination(player.position);

            yield return null;
        }

        navAgent.ResetPath();
        navAgent.speed = walkingSpeed;
        IsChasing = false;
    }

    private IEnumerator ExhaustedRoutine()
    {
        IsExhausted = true;
        navAgent.isStopped = true;
        FreezeAnimation(true);
        yield return new WaitForSeconds(3f);
        FreezeAnimation(false);
        stamina.CurrentValue = stamina.MaxValue * 0.5f;
        navAgent.isStopped = false;
        IsExhausted = false;
        if (!IsPlayerTooFar)
        {
            IsInAgro = true;
        }
    }

    private IEnumerator FleeRoutine()
    {
        IsFleeing = true;
        IsInAgro = false;
        SetAnimation("isRunning");
        Vector3 fleeDirection = (transform.position - player.position).normalized;

        if (NavMesh.SamplePosition(transform.position + fleeDirection * 20f, out NavMeshHit hit, 20f, NavMesh.AllAreas))
        {
            navAgent.speed = 10f;
            navAgent.SetDestination(hit.position);
            yield return new WaitUntil(() => !navAgent.pathPending && navAgent.remainingDistance <= navAgent.stoppingDistance);
        }
        IsFleeing = false;
    }

    private IEnumerator MeeleeAttackRoutine()
    {
        IsAttacking = true;
        IsInAgro = true;
        navAgent.ResetPath();
        navAgent.isStopped = true;

        SetAnimation("isAttacking");

        float timer = 0f;
        while (timer < attackWindupTime)
        {
            FaceTarget(player.position);
            timer += Time.deltaTime;
            yield return null;
        }

        if (IsPlayerInMeleeRange)
        {
            player.GetComponent<PlayerAttribute>().TakeDamage(meeleeDamage, transform.position);
        }

        lastAttackTime = Time.time;

        yield return new WaitForSeconds(0.5f);

        navAgent.isStopped = false;
        IsAttacking = false;
    }

    private void FaceTarget(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;

        StopAllCoroutines();

        navAgent.isStopped = true;
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        GameEvents.TriggerQuestAction(GoalType.Kill, boarID, 1);
        PlaySound(deathSoundEffect);


        if (!string.IsNullOrEmpty(spawnPointID))
        {
            GameEvents.TriggerBoarKilled(spawnPointID);
        }

        if (TryGetComponent<Unity.Behavior.BehaviorGraphAgent>(out var behaviorAgent))
        {
            behaviorAgent.enabled = false;
        }

        if (smokeEffectPrefab != null)
        {
            Instantiate(smokeEffectPrefab, transform.position, smokeEffectPrefab.transform.rotation, transform);
        }

        StartCoroutine(DeathTiltRoutine());
    }

    private IEnumerator PoisonDeathRoutine()
    {
        float timer = 0f;

        while (timer < poisonDeathDelay)
        {
            if (IsDead) yield break;
            timer += Time.deltaTime;
            yield return null;
        }

        if (!IsDead)
        {
            Debug.Log("Boar succumbed to poison!");
            Die();
        }
    }

    private IEnumerator DeathTiltRoutine()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, 0f, tiltAngle);

        float elapsed = 0f;
        while (elapsed < tiltDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / tiltDuration;

            transform.rotation = Quaternion.Slerp(startRotation, endRotation, progress);
            yield return null;
        }

        transform.rotation = endRotation;

        BoarAliveState(false);
    }

    public bool AssignPlayer(Transform playerTransform)
    {
        if (playerTransform == null)
        {
            Debug.LogError("Player transform is null. Cannot assign to BoarBehaviour.");
            return false;
        }
        player = playerTransform;
        return true;
    }

    public void Harvest()
    {
        if (!IsDead) return;

        if (InventoryManager.Instance.AddItem(itemDrop, itemDropQuantity))
        {
            GameEvents.TriggerQuestAction(GoalType.Harvest, itemDrop, itemDropQuantity);
            WaterfallAnnouncer.Instance?.Announce($"Harvested {itemDropQuantity} meat.");
            Debug.Log("Boar harvested. Dropping resources.");

            if (!string.IsNullOrEmpty(boarID) && ObjectRegistry.Instance != null)
            {
                ObjectRegistry.Unregister(boarID, transform);
            }

            Destroy(gameObject);
        }
    }

    private void SetAnimation(string activeBoolName)
    {
        if (boarAnimation == null) return;

        boarAnimation.SetBool("isWalking", false);
        boarAnimation.SetBool("isRunning", false);
        boarAnimation.SetBool("isCharging", false);
        boarAnimation.SetBool("isAttacking", false);
        boarAnimation.SetBool("isIdle", false);

        if (!string.IsNullOrEmpty(activeBoolName))
        {
            boarAnimation.SetBool(activeBoolName, true);
        }
    }

    private void FreezeAnimation(bool freeze)
    {
        if (boarAnimation != null)
        {
            boarAnimation.speed = freeze ? 0f : 1f;
        }
    }

    private void BoarAliveState(bool isAlive)
    {
        if (aliveBoarModel != null)
        {
            aliveBoarModel.SetActive(isAlive);
        }
        if (deadBoarModel != null)
        {
            deadBoarModel.SetActive(!isAlive);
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
