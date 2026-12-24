using UnityEngine;

public class TeleportPlayerManager : MonoBehaviour
{
    public static TeleportPlayerManager Instance;

    [SerializeField] private Transform playerTransform;
    [SerializeField] private CharacterController characterController;

    [SerializeField] private DestinationIdentifier[] destinations;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogWarning("Multiple instances of TeleportPlayerManager detected. Destroying duplicate.");
            Destroy(gameObject);
        }
    }
    public void TeleportPlayer(string targetID)
    {
        foreach (var dest in destinations)
        {
            if (dest.destinationID == targetID)
            {
                characterController.enabled = false;
                playerTransform.position = dest.destinationTransform.position;
                playerTransform.rotation = dest.destinationTransform.rotation;
                characterController.enabled = true;

                FindAnyObjectByType<WorldOptimizer>()?.UpdateTerrainVisibility();
                return;
            }
        }
    }
}
