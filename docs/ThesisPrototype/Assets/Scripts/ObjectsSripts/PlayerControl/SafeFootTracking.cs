using UnityEngine;

public class SafeFootTracking : MonoBehaviour
{
    private CharacterController characterController;
    private Vector3 lastSafePosition;

    [HideInInspector] public bool isInWater = false;

    [Header("Foot SphereCast Settings")]
    [Tooltip("Layers considered valid dry ground.")]
    [SerializeField] private LayerMask groundLayer;
    [Tooltip("Radius of the sphere cast to prevent missing small crevices.")]
    [SerializeField] private float sphereRadius = 0.4f;
    [Tooltip("How far down to cast from the origin.")]
    [SerializeField] private float castDistance = 1.5f;
    [Tooltip("Maximum walkable slope angle in degrees.")]
    [SerializeField] private float maxSlopeAngle = 45f;

    [Header("Timing")]
    [Tooltip("How often to sample and update safe footing (in seconds).")]
    [SerializeField] private float updateInterval = 0.2f;
    private float timer;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        lastSafePosition = transform.position;
    }

    private void Update()
    {
        if (isInWater) return;

        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            TryUpdateSafeFooting();
            timer = 0f;
        }
    }

    private void TryUpdateSafeFooting()
    {
        if (IsInWater()) return;

        Vector3 origin = transform.position + Vector3.up * 0.5f;
        RaycastHit hit;

        if (Physics.SphereCast(origin, sphereRadius, Vector3.down, out hit, castDistance, groundLayer))
        {
            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

            if (slopeAngle <= maxSlopeAngle)
            {
                lastSafePosition = hit.point;
            }
        }
    }

    public bool IsInWater()
    {
        GameObject[] waterObjects = GameObject.FindGameObjectsWithTag("Water");
        foreach (GameObject water in waterObjects)
        {
            BoxCollider waterBox = water.GetComponent<BoxCollider>();
            if (waterBox != null && waterBox.bounds.Contains(transform.position))
            {
                return true;
            }
        }
        return false;
    }

    public void ResetSafePosition()
    {
        if (characterController != null) characterController.enabled = false;

        transform.position = lastSafePosition;

        if (characterController != null) characterController.enabled = true;

        isInWater = false;
    }
}
