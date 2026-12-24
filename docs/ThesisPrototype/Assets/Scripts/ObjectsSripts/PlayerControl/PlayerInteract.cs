using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField]private float interactRange = 5f;
    [SerializeField]private LayerMask interactableLayer;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Debug.Log("Interact input received.");
        if (context.performed)
        {
            PerformInteract();
        }
    }

    private void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            PerformInteract();
        }
    }

    void PerformInteract()
    {
        Debug.Log("F Key Pressed - Raycasting...");
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactRange, interactableLayer))
        {
            if (hit.transform.TryGetComponent(out BoarBehaviour boarController))
            {
                if (boarController.IsDead)
                {
                    boarController.Harvest();
                }
            }
            if(hit.transform.TryGetComponent(out SquirrelBehaviour squirrel))
            {
                if (squirrel.IsDead)
                {
                    squirrel.Harvest();
                }
            }
            if (hit.transform.TryGetComponent(out DialogueTrigger dialogueTrigger))
            {
                dialogueTrigger.TriggerDialogue();
            }
            if (hit.transform.TryGetComponent(out NPCInteractable npcInteractable))
            {
                npcInteractable.Interact();
            }
            if (hit.transform.TryGetComponent(out WaterTrap watertrap))
            {
                watertrap.Collect();
            }
            if (hit.transform.TryGetComponent(out SleepingArea sleepingArea))
            {
                sleepingArea.TryToSleep();
            }
        }
    }
}
