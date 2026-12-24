using UnityEngine;

public class PlayerScanner : MonoBehaviour
{
    [Header("Detection Configuration")]
    [SerializeField] private float scanRange = 10f;
    [SerializeField] private Transform cameraTransform;

    [Header("Debugging")]
    [SerializeField] private bool showScan = true;

    private void Update()
    {
        PerformScan();
    }

    private void PerformScan()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (showScan)
        {
            Debug.DrawRay(ray.origin, ray.direction * scanRange, Color.red);

            if (Physics.Raycast(ray, out hit, scanRange))
            {
                if (hit.collider.TryGetComponent(out Discoverable target))
                {
                    string recordID = target.GetID();

                    if (!string.IsNullOrEmpty(recordID))
                    {
                        RecordManager.Instance.RegisterDiscovery(recordID);
                    }
                }
            }
        }
    }
}
