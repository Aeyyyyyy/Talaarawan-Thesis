using UnityEngine;

public class AreaZone : MonoBehaviour
{
    [SerializeField] private string areaName;
    private Color zoneColor = Color.green;

    private bool playerInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !playerInside)
        {
            playerInside = true;

            if (ZoneAnnouncerManager.Instance != null)
            {
                ZoneAnnouncerManager.Instance.AnnounceZone(areaName);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && playerInside)
        {
            playerInside = false;
        }
    }

}
