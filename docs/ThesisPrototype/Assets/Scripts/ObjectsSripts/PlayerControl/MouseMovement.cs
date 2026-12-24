using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 0.01f;
    public Transform playerBody;

    private float xRotation = 0f;
    private Vector2 lookInput;

    //private bool canLook = true;

    //private void OnEnable()
    //{
    //    GameEvents.UITurnUpdated += HandleCameraState;
    //}

    //private void OnDisable()
    //{
    //    GameEvents.UITurnUpdated -= HandleCameraState;
    //}

    void Start()
    {
        //Locks the cursor to the center of the screen
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void OnLookInput(InputAction.CallbackContext context)
    {
        //Captures mouse input
        lookInput = context.ReadValue<Vector2>();
    }

    void Update()
    {
        if (UIStateChecker.IsAnyUIActive())
        {
            // Clear input so the camera doesn't jerk when closing the menu
            lookInput = Vector2.zero;
            return;
        }
        if (PlayerAttribute.Instance != null && PlayerAttribute.Instance.EyeShutOff)
        {
            lookInput = Vector2.zero;
            return;
        }
        // Calculate sensitivity
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // Vertical rotation
        xRotation -= mouseY;//avoids inverted controls
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);//avoids over-rotation
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);//converts to quaternion so that unity can understand

        // Horizontal rotation also rotates the player body
        playerBody.Rotate(Vector3.up * mouseX);

        // fix for infinite spin
        lookInput = Vector2.zero;
    }

    //private void HandleCameraState(bool isUIActive)
    //{
    //    canLook = !isUIActive;
    //}
}