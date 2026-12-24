using UnityEngine;

public class FishAi : MonoBehaviour
{
    [Header("Detection Configuration")]
    [SerializeField] private float detectionRadius = 6f;
    [SerializeField] private float movementThreshold = 0.1f;
    [SerializeField] private float curiosityRaduis = 10f;

    [Header("Movement Configuration")]
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float investigateSpeed = 1.5f;
    [SerializeField] private float fleeSpeed = 10f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float minCuriosityTime = 3f;
    [SerializeField] private float maxCuriosityTime = 8f;

    [Header("References")]
    [SerializeField] private BoxCollider fishZone;
    [SerializeField] private Transform player;
    [SerializeField] private CharacterController playerController;
    [SerializeField] private string itemToGive;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fishSoundClip;

    private Vector3 targerWanderSpot;
    private float changeTargetTimer;
    private float curiosityTimer = 5f;
    private bool isCurious = true;
    private Vector3 fleeTargetSpot;
    private bool isFleeing = false;
    public void SetPlayerReference(BoxCollider fishZoneSpawn,Transform playerTransform, CharacterController controller)
    {
        fishZone = fishZoneSpawn;
        player = playerTransform;
        playerController = controller;
    }
    private void Start()
    {
        if (!string.IsNullOrEmpty(itemToGive) && ObjectRegistry.Instance != null)
        {
            ObjectRegistry.Register(itemToGive, transform);
        }

        PickNewWanderSpot();
    }

    private void Update()
    {
        if (player == null)
        {
            Wander();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        float playerSpeed = playerController.velocity.magnitude;

        if(distanceToPlayer < detectionRadius && playerSpeed > movementThreshold)
        {
            if (!isFleeing)
            {
                StartFleeing(player.position);
            }
        }
        if (isFleeing)
        {
            ExecuteFlee();
        }
        else if (isCurious && distanceToPlayer < curiosityRaduis && playerSpeed <= movementThreshold)
        {
            Investigate();
        }
        else
        {
            Wander();
            if (distanceToPlayer > curiosityRaduis) isCurious = true;
        }
    }
        void PickNewWanderSpot()
    {
        if (fishZone == null)
        {
            return;
        }

        Bounds b = fishZone.bounds;

        targerWanderSpot = new Vector3(
            Random.Range(b.min.x, b.max.x),
            Random.Range(b.min.y, b.max.y),
            Random.Range(b.min.z, b.max.z)
        );
    }
    void MoveInDirection(Vector3 direction, float speed)
    {
        if (direction == Vector3.zero)
        {
            return;
        }

        Quaternion targetRoation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRoation, rotationSpeed * Time.deltaTime);

        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        if (fishZone != null && !fishZone.bounds.Contains(transform.position))
        {
            PickNewWanderSpot();
        }
    }
    void StartFleeing(Vector3 dangerSource)
    {
        isFleeing = true;
        isCurious = false;

        Vector3 runDirection = (transform.position - dangerSource).normalized;

        fleeTargetSpot = transform.position + (runDirection * 10f);

        if (fishZone != null)
        {
            fleeTargetSpot = fishZone.ClosestPoint(fleeTargetSpot);
        }
    }

    void ExecuteFlee()
    {
        Vector3 direction = (fleeTargetSpot - transform.position).normalized;
        MoveInDirection(direction, fleeSpeed);

        if (Vector3.Distance(transform.position, fleeTargetSpot) < 1.0f)
        {
            isFleeing = false;
            curiosityTimer = Random.Range(minCuriosityTime, maxCuriosityTime);
            PickNewWanderSpot();
        }
    }

    void Investigate()
    {
        curiosityTimer -= Time.deltaTime;

        if (curiosityTimer <= 0f)
        {
            isCurious = false;
            PickNewWanderSpot();
            return;
        }

        if (Vector3.Distance(transform.position, player.position) > 2f)
        {
            Vector3 investigateDirection = (player.position - transform.position).normalized;
            MoveInDirection(investigateDirection, investigateSpeed);
        }
    }

    void Wander()
    {
        if (Vector3.Distance(transform.position, targerWanderSpot) < 0.5f || changeTargetTimer > 10f)
        {
            PickNewWanderSpot();
            changeTargetTimer = 0f;
        }

        changeTargetTimer += Time.deltaTime;
        Vector3 wanderDirection = (targerWanderSpot - transform.position).normalized;
        MoveInDirection(wanderDirection, wanderSpeed);
    }

    public void HarvestFish()
    {
        if(InventoryManager.Instance.AddItem(itemToGive, 1))
        {
            if (fishSoundClip != null)
            {
                PlaySound(fishSoundClip);
            }
            GameEvents.TriggerQuestAction(GoalType.Harvest, itemToGive, 1);
            GameEvents.TriggerQuestAction(GoalType.Gather, itemToGive, 1);
            GameEvents.TriggerQuestAction(GoalType.Kill, "fish", 1);

            if (!string.IsNullOrEmpty(itemToGive) && ObjectRegistry.Instance != null)
            {
                ObjectRegistry.Unregister(itemToGive, transform);
            }
            Destroy(gameObject);
        }
    }

    public void StartledByPlayer(Vector3 playerPosition)
    {
        StartFleeing(playerPosition);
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
