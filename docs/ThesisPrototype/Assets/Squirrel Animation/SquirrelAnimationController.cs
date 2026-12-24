
using UnityEngine;

public class SquirrelAnimation : MonoBehaviour
{
    public Animator animator;

    [Header("Movement Detection")]
    [SerializeField] private float movementThreshold = 0.05f;

    private Vector3 lastPosition;
    private bool isRunning;

    private void Awake()
    {
        Debug.Log("[SquirrelAnimation] AWAKE", this);

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (animator == null)
        {
            Debug.LogError(
                "[SquirrelAnimation] NO ANIMATOR FOUND",
                this
            );
            enabled = false;
            return;
        }

        Debug.Log(
            "[SquirrelAnimation] Animator object: " +
            animator.gameObject.name,
            this
        );

        Debug.Log(
            "[SquirrelAnimation] Controller: " +
            (animator.runtimeAnimatorController != null
                ? animator.runtimeAnimatorController.name
                : "NONE"),
            this
        );

        // Animation should not move the squirrel by itself.
        animator.applyRootMotion = false;
    }

    private void Start()
    {
        lastPosition = transform.position;

        // Start with the animation stopped.
        animator.speed = 0f;

        Debug.Log("[SquirrelAnimation] START", this);
    }

    private void Update()
    {
        Vector3 currentPosition = transform.position;
        Vector3 movement = currentPosition - lastPosition;

        // Ignore vertical movement when checking whether the squirrel runs.
        movement.y = 0f;

        bool moving = movement.magnitude >
                      movementThreshold * Time.deltaTime;

        if (moving != isRunning)
        {
            isRunning = moving;
            animator.speed = isRunning ? 1f : 0f;
        }

        lastPosition = currentPosition;
    }
}
