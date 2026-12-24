using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] private float pickupRange = 3f;
    [SerializeField] private LayerMask pickupLayer;
    public void OnPickup(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            pickUpRaycast();
        }
    }

    void pickUpRaycast()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupRange, pickupLayer))
        {
            if (hit.transform.TryGetComponent(out PickupItem pickupItem))
            {
                pickupItem.OnPickedup(gameObject);
                Debug.Log("Item Picked Up: " + hit.transform.name);
            }
        }
        else
        {
            Debug.Log("Hit an object, but it was filtered out by the pickupLayer mask!");
        }
    }
}
