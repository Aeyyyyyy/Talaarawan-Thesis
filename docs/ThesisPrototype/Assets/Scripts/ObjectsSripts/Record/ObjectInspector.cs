using UnityEngine;

public class ObjectInspector : MonoBehaviour
{
    [SerializeField] private float inspectRange = 5f;

    private Discoverable currentLookedAtObject;

    private void Update()
    {
        CheckForDiscoverable();
    }

    private void CheckForDiscoverable()
    {
        if (UIStateChecker.IsAnyUIActive())
        {
            return;
        }
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, inspectRange))
        {
            Discoverable discoverable = hit.collider.GetComponentInParent<Discoverable>();
            if (discoverable != null)
            {
                if (currentLookedAtObject != discoverable)
                {
                    currentLookedAtObject = discoverable;
                    Records recordData = RecordDatabase.Instance.GetRecordByID(currentLookedAtObject.GetID());
                    InspectorUIController.Instance.ShowInspection(recordData);
                }
                return;
            }
        }
        if (currentLookedAtObject != null)
        {
            currentLookedAtObject = null;
            InspectorUIController.Instance.HideInInspector();
        }
    }
}
