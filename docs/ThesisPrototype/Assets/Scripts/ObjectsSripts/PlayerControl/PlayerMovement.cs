using System.Collections;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    public CharacterController controller;
    [SerializeField]private Transform groundCheck;
    [SerializeField]private Animator walkingAnimation;
    [SerializeField]private HeadWaterCheck headWaterCheck;

    [Header("Movement Stats")]
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float sprintSpeed = 30f;
    [SerializeField] private float jumpHeight = 2.5f;
    [SerializeField] private float gravity = -40f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowSpeed = 10f;
    [SerializeField] private float sprintHungerDrainRate = 1f;

    [Header("Detection Settings")]
    [SerializeField] private LayerMask groundMask;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private AudioClip footstepClip;
    [SerializeField] private AudioClip waterFootstepClip;
    [SerializeField] private AudioClip underWaterFootstepClip;
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private float walkStepInterval = 0.5f;
    [SerializeField] private float sprintStepInterval = 0.3f;
    private float footstepTimer = 0f;
    private bool isInWater = false;


    public bool canMove = true;

    private Vector2 moveInput;
    private Vector3 velocity;
    private bool isGrounded;

    private bool isSprintingInput = false;
    private bool isMovingInput = false;
    private bool isSprinting = false;

    private Coroutine hungerDrainCoroutine;
    private PlayerAttribute playerAttribute;

    private void OnEnable()
    {
        GameEvents.UITurnUpdated += MovementStateToggle;
        GameEvents.OnPlayerStarve += ForceStopSprint;
    }

    private void OnDisable()
    {
        GameEvents.UITurnUpdated -= MovementStateToggle;
        GameEvents.OnPlayerStarve -= ForceStopSprint;
    }
    private void Awake()
    {
        playerAttribute = GetComponent<PlayerAttribute>();
    }
    void Update()
    {
        if (PlayerAttribute.Instance != null && PlayerAttribute.Instance.EyeShutOff)
        {
            return;
        }
        if (UIStateChecker.IsAnyUIActive() || SettingsManager.isSettingsOpen)
        {
            return;
        }
        bool hasSphereGround = Physics.CheckSphere(groundCheck.position, 0.3f, groundMask);
        bool hasRaycastGround = Physics.Raycast(transform.position, Vector3.down, 1.8f, groundMask);

        isGrounded = controller.isGrounded || hasSphereGround || hasRaycastGround;

        if (groundCheck != null)
        {
            isInWater = Physics.CheckSphere(groundCheck.position, 0.3f, waterLayer);
        }

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        else
        {
            float gravityToApply = gravity;

            if (velocity.y < 0.5f)
            {
                gravityToApply *= fallMultiplier;
            }

            velocity.y += gravityToApply * Time.deltaTime;
        }
        controller.Move(velocity * Time.deltaTime);

        if (!canMove)
        {
            return;
        }
        walkingAnimation.SetBool("isWalking", isMovingInput);

        Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        float currentMoveSpeed = moveSpeed;
        if (playerAttribute.hungerState == PlayerAttribute.HungerState.Starving)
        {
            currentMoveSpeed = lowSpeed;
        }
        else if (isSprinting)
        {
            currentMoveSpeed = sprintSpeed;
        }
        controller.Move(moveDirection * currentMoveSpeed * Time.deltaTime);

        HandleFootSteps();
    }

    private void HandleFootSteps()
    {
        bool headInWater = headWaterCheck != null && headWaterCheck.IsSubmerged;

        bool canPlayFootsteps = isGrounded || headInWater;

        if (!canPlayFootsteps || !isMovingInput || !canMove)
        {
            footstepTimer = 0f;

            if (footstepAudioSource != null && footstepAudioSource.isPlaying)
            {
                footstepAudioSource.Stop();
            }
            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            if (footstepAudioSource != null)
            {
                AudioClip clipToPlay = footstepClip;

                if (headInWater && underWaterFootstepClip != null)
                {
                    clipToPlay = underWaterFootstepClip;
                }
                else if (isInWater && waterFootstepClip != null)
                {
                    clipToPlay = waterFootstepClip;
                }

                if (clipToPlay != null)
                {
                    float sfxVolume = SettingsManager.GetSFXVolume();
                    footstepAudioSource.PlayOneShot(clipToPlay, sfxVolume);
                }
            }

            footstepTimer = isSprinting ? sprintStepInterval : walkStepInterval;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        isMovingInput = moveInput.magnitude > 0.1f;

        EvaluateSprintingState();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
        {
            isSprintingInput = true;
        }
        else if (context.canceled)
        {
            isSprintingInput = false;
        }

        EvaluateSprintingState();
    }
    private void EvaluateSprintingState()
    {
        bool canSprint = isSprintingInput && isMovingInput && playerAttribute.hungerState != PlayerAttribute.HungerState.Starving;

        if (canSprint && !isSprinting)
        {
            isSprinting = true;

            if (hungerDrainCoroutine == null)
            {
                hungerDrainCoroutine = StartCoroutine(SprintHungerDrainRoutine());
            }
        }
        else if (!canSprint && isSprinting)
        {
            ForceStopSprint();
        }
    }
    private void ForceStopSprint()
    {
        isSprinting = false;
        if (hungerDrainCoroutine != null)
        {
            StopCoroutine(hungerDrainCoroutine);
            hungerDrainCoroutine = null;
        }
    }
    private void MovementStateToggle(bool isUIActive)
    {
        canMove = !isUIActive;

        if (!canMove)
        {
            moveInput = Vector2.zero;

            isMovingInput = false;
            isSprintingInput = false;

            ForceStopSprint();

            walkingAnimation.SetBool("isWalking", false);
        }
    }
    private IEnumerator SprintHungerDrainRoutine()
    {
        while (isSprinting)
        {
            playerAttribute.ConsumeHunger(sprintHungerDrainRate * Time.deltaTime);
            yield return null;
        }
    }

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;

        if (!enabled)
        {
            moveInput = Vector2.zero;
            isMovingInput = false;
            isSprintingInput = false;
            ForceStopSprint();
            walkingAnimation.SetBool("isWalking", false);
        }
    }
}