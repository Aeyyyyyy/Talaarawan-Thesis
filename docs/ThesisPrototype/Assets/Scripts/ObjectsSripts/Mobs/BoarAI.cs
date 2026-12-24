using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BoarAI : MonoBehaviour
{
    public enum BoarState
    {
        Idle,
        WalkAround,
        Wary,
        Pursuing,
        Tired,
        Fleeing,
        Dead
    }

    [Header("Attributes")]
    [SerializeField] private Attribute health;
    [SerializeField] private Attribute stamina;

    [Header("Detection Zones")]
    [SerializeField] private float waryRadius = 15f;
    [SerializeField] private float hostileRadius = 8f;
    [SerializeField] private float attackRadius = 2.5f;
    [SerializeField] private float safeDistance = 25f;

    [Header("Settings")]
    [SerializeField] private BoarState currentState = BoarState.Idle;
    [SerializeField] private float staminaDrainRate = 30f;
    [SerializeField] private float staminaRecoveryRate = 20f;
    [SerializeField] private float fleeHealthThreshold = 20f;
    [SerializeField] private float fleeSpeed = 2f;
    [SerializeField] private float uninjuredFleeSpeed = 10f;
    [SerializeField] private string boarID = "boar";
    [SerializeField] private string dropItemID;
    [SerializeField] private int resourceAmount = 5;

    [Header("References")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Transform player;
    [SerializeField] private Animator boarAnimation;

    [Header("Charge Settings")]
    [SerializeField] private float chargeWindupTime = 1.5f;
    [SerializeField] private float chargeDistance = 12f;
    [SerializeField] private float chargeSpeed = 12f;

    private BoarState lastState;
    private bool isWandering = false;
    private bool isExhausted = false;
    private bool isDead = false;
    private bool isCharging = false;

    public string spawnPointID;

    private void Start()
    {
        health.Initialize();
        stamina.Initialize();

        if (boarAnimation == null) boarAnimation = GetComponentInChildren<Animator>();

        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;

        StartCoroutine(wanderLoop());
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        HandleState(distanceToPlayer);
        ExecuteState(distanceToPlayer);
        HandleRecovery();

        if (currentState != lastState)
        {
            SyncAnimation();
            lastState = currentState;
        }
    }

    private void HandleState(float distance)
    {
        if (health.CurrentValue <= 0)
        {
            return;
        }

        if (isExhausted)
        {
            currentState = BoarState.Tired;
            return;
        }

        if (health.CurrentValue <= fleeHealthThreshold)
        {
            currentState = BoarState.Fleeing;
            Debug.Log("Boar is fleeing from the player!");
            return;
        }


        if (distance <= hostileRadius && stamina.CurrentValue > 20)
        {
            if (!isCharging)
            {
                currentState = BoarState.Pursuing;
                Debug.Log("Boar is pursuing the player!");
            }
        }
        else if (distance <= waryRadius && currentState != BoarState.Pursuing && currentState != BoarState.Fleeing)
        {
            currentState = BoarState.Wary;
            Debug.Log("Boar is wary of the player!");
        }
        else if (distance > safeDistance && currentState != BoarState.Fleeing && !isCharging)
        {
            currentState = BoarState.Idle;
        }
    }

    private void ExecuteState(float distance)
    {
        switch (currentState)
        {
            case BoarState.Wary:
                navAgent.ResetPath();
                FaceTarget(player.position);
                break;
            case BoarState.Pursuing:
                if (!isCharging && !isExhausted)
                {
                    if (distance <= hostileRadius)
                    {
                        StartCoroutine(ChargeSequence());
                    }
                    else
                    {
                        navAgent.speed = uninjuredFleeSpeed;
                        navAgent.SetDestination(player.position);
                    }
                }
                break;
            case BoarState.Fleeing:
                navAgent.speed = (health.CurrentValue <= fleeHealthThreshold) ? fleeSpeed : uninjuredFleeSpeed;

                if (distance < safeDistance)
                {
                    if (navAgent.remainingDistance < 2f)
                    {
                        Vector3 fleeDirection = (transform.position - player.position).normalized * 15f;
                        if (NavMesh.SamplePosition(fleeDirection, out NavMeshHit hit, 15f, NavMesh.AllAreas))
                        {
                            navAgent.SetDestination(hit.position);
                        }
                    }
                }
                else
                {
                    if (!navAgent.pathPending && navAgent.remainingDistance <= navAgent.stoppingDistance)
                    {
                        currentState = BoarState.Idle;
                        Debug.Log("Boar has successfully fled and is now idle.");
                    }
                }
                break;
            case BoarState.Tired:
                navAgent.ResetPath();
                break;
        }
    }

    private void HandleRecovery()
    {
        if (currentState != BoarState.Pursuing && !isCharging)
        {
            stamina.CurrentValue += staminaRecoveryRate * Time.deltaTime;
        }
    }

    private IEnumerator ExhaustedRoutine()
    {
        isExhausted = true;
        yield return new WaitForSeconds(5f);
        isExhausted = false;
        currentState = BoarState.Fleeing;
    }

    private void Die()
    {
        StopAllCoroutines();
        isDead = true;
        currentState = BoarState.Dead;
        if (navAgent.isOnNavMesh) navAgent.isStopped = true;
        navAgent.isStopped = true;
        gameObject.layer = LayerMask.NameToLayer("Interactable");
        GameEvents.TriggerQuestAction(GoalType.Kill, boarID, 1);
        GameEvents.TriggerBoarKilled(spawnPointID);
        //animation
    }

    public void TakeDamage(float dmg, Vector3 attackOrigin)
    {
        if (isDead)
        {
            return;
        }

        health.CurrentValue -= dmg;
        Debug.Log($"Boar took {dmg} damage. Current health: {health.CurrentValue}");

        if (health.CurrentValue <= 0)
        {
            Die();
        }

        float distanceToOrigin = Vector3.Distance(transform.position, attackOrigin);

        if (distanceToOrigin <= safeDistance)
        {
            currentState = BoarState.Pursuing;
            FaceTarget(attackOrigin);
            Debug.Log("Boar is pursuing the player after being attacked!");
        }
        else
        {
            currentState = BoarState.Fleeing;

            Vector3 fleeDirection = (transform.position - attackOrigin).normalized;
            Vector3 fleeTarget = transform.position + fleeDirection * 20f;

            if (NavMesh.SamplePosition(fleeTarget, out NavMeshHit hit, 20f, NavMesh.AllAreas))
            {
                navAgent.speed = uninjuredFleeSpeed;
                navAgent.SetDestination(hit.position);
            }
        }
    }

    private void FaceTarget(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 5f);
        }
    }

    private IEnumerator wanderLoop()
    {
        while (!isDead)
        {
            if (currentState == BoarState.Idle && !isWandering && !isCharging)
            {
                StartCoroutine(moveToNewRandomPoint());
            }
            else if (currentState == BoarState.WalkAround)
            {
                if (!navAgent.pathPending && navAgent.remainingDistance <= navAgent.stoppingDistance + 0.1f)
                {
                    currentState = BoarState.Idle;
                    navAgent.ResetPath();
                }
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator moveToNewRandomPoint()
    {
        isWandering = true;

        currentState = BoarState.Idle;
        yield return new WaitForSeconds(Random.Range(2f, 5f));

        Vector3 randomDest = transform.position + Random.insideUnitSphere * 15f;

        if (NavMesh.SamplePosition(randomDest, out NavMeshHit hit, 15f, NavMesh.AllAreas))
        {
            navAgent.speed = 2f;
            navAgent.SetDestination(hit.position);

            yield return new WaitUntil(() => navAgent.pathPending || navAgent.hasPath);

            currentState = BoarState.WalkAround;
        }

        isWandering = false;
    }

    private IEnumerator ChargeSequence()
    {
        isCharging = true;
        navAgent.ResetPath();

        float timer = 0;
        while (timer < chargeWindupTime)
        {
            FaceTarget(player.position);
            timer += Time.deltaTime;
            yield return null;
        }

        Vector3 targetDirection = (player.position - transform.position).normalized;
        targetDirection.y = 0;
        Vector3 chargeEndPosition = transform.position + (targetDirection * chargeDistance);

        navAgent.speed = chargeSpeed;
        navAgent.acceleration = 100f;
        navAgent.SetDestination(chargeEndPosition);

        bool hasDealDamage = false;
        while (navAgent.pathPending || navAgent.remainingDistance > 0.5f)
        {
            stamina.CurrentValue -= staminaDrainRate * Time.deltaTime;

            if (!hasDealDamage)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.position);

                if (distanceToPlayer <= attackRadius)
                {
                    player.GetComponent<PlayerAttribute>().TakeDamage(20f, transform.position);
                    hasDealDamage = true;
                }
            }

            if (stamina.CurrentValue <= 0)
            {
                break;
            }

            yield return null;
        }

        navAgent.speed = 2f;
        navAgent.acceleration = 8f;
        yield return new WaitForSeconds(2f);

        if (stamina.CurrentValue <= 0)
        {
            yield return StartCoroutine(ExhaustedRoutine());
        }

        isCharging = false;
    }

    private void SyncAnimation()
    {
        if (isDead)
        {
            return;
        }

        if (currentState == BoarState.Wary)
        {
            boarAnimation.SetBool("isWalking", false);
            boarAnimation.SetBool("isRunning", false);
            return;
        }

        boarAnimation.SetBool("isWalking", currentState == BoarState.WalkAround);
        boarAnimation.SetBool("isRunning", currentState == BoarState.Pursuing || currentState == BoarState.Fleeing);
    }

    public void Harvest()
    {
        if (!isDead)
        {
            return;
        }
        Debug.Log("Boar harvested for resources.");
        StopAllCoroutines();
        InventoryManager.Instance.AddItem(dropItemID, resourceAmount);
        GameEvents.TriggerQuestAction(GoalType.Harvest, dropItemID, resourceAmount);
        Destroy(gameObject);
    }

    public bool GetIsDead()
    {
        return isDead;
    }
}
