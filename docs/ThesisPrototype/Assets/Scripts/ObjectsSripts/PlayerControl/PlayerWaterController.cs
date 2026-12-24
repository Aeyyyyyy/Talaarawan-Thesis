using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerWaterController : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private float buoyancyStrength = 5f;
    [SerializeField] private float waterDrag = 0.99f;
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private float verticalSwimSpeed = 8f;
    [SerializeField] private float swimSpeed = 5f;
    [SerializeField] private float waterGravity = -15f;

    [Header("Controls")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference diveAction;

    [Header("Visuals")]
    [SerializeField] private Image waterOverlay;

    [Header("Events")]
    public UnityEvent OnEnterWater;
    public UnityEvent OnExitWater;

    [SerializeField]private CharacterController characterController;
    private int waterTriggerCount = 0;
    public bool isUnderWater => waterTriggerCount > 0;
    private float waterSurfaceY;
    private Vector3 waterVelocity;

    private void Start()
    {
        if(waterOverlay != null)
        {
            waterOverlay.enabled = false;
        }
    }

    private void Update()
    {
        if (isUnderWater)
        {
            HandleWaterMovement();
            HandleVisuals();
        }
        else
        {
            waterVelocity = Vector3.zero;
        }
    }

    private void HandleWaterMovement()
    {
        float depth = waterSurfaceY - (transform.position.y + 0.5f);

        waterVelocity.y += waterGravity * Time.deltaTime;

        if (depth > 0)
        {
            float clampedDepth = Mathf.Clamp(depth, 0, 1.0f);
            waterVelocity.y += buoyancyStrength * clampedDepth * Time.deltaTime;
        }

        if (jumpAction.action.IsPressed())
        {
            waterVelocity.y += verticalSwimSpeed * 5f * Time.deltaTime;
        }
        else if (diveAction.action.IsPressed())
        {
            waterVelocity.y -= verticalSwimSpeed * 5f * Time.deltaTime;
        }

        //dont touch reserved code
        //waterVelocity.y = Mathf.Lerp(waterVelocity.y, 0, waterDrag * Time.deltaTime);
        waterVelocity.y *= waterDrag;

        Vector2 input = moveAction.action.ReadValue<Vector2>(); ;
        Vector3 moveDirection = transform.right * input.x + transform.forward * input.y;

        characterController.Move((moveDirection * swimSpeed + waterVelocity) * Time.deltaTime);
    }

    private void HandleVisuals()
    {
        bool isCameraUnderWater = Camera.main.transform.position.y < waterSurfaceY;

        if (waterOverlay != null)
        {
            waterOverlay.enabled = isCameraUnderWater;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & waterLayer) != 0)
        {
            waterTriggerCount++;
            if (waterTriggerCount == 1)
            {
                waterSurfaceY = other.bounds.max.y;
                waterVelocity = Vector3.zero;
                OnEnterWater.Invoke();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (((1 << other.gameObject.layer) & waterLayer) != 0)
        {
            waterTriggerCount--;
            if (waterTriggerCount <= 0)
            {
                waterTriggerCount = 0;
                if (waterOverlay != null) waterOverlay.enabled = false;
                OnExitWater.Invoke();
            }
        }
    }
}
