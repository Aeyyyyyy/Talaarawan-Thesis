using UnityEngine;
using TMPro;

public class ScreenSpaceFollower : MonoBehaviour
{
    private Transform npcHeadTarget;
    private Vector2 screenOffset = new Vector2(0, 45f);

    [SerializeField] private float maxVisibilityDistance = 25f;

    private RectTransform rectTransform;
    private TextMeshProUGUI textComponent;
    private Camera mainCamera;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        textComponent = GetComponent<TextMeshProUGUI>();
        mainCamera = Camera.main;
    }

    public void Setup(Transform targetTransform, string displayName)
    {
        npcHeadTarget = targetTransform;
        textComponent.text = displayName;
    }

    private void LateUpdate()
    {
        if (npcHeadTarget == null || !npcHeadTarget.gameObject.activeInHierarchy || UIStateChecker.IsAnyUIActive())
        {
            textComponent.enabled = false;
            return;
        }

        Vector3 cameraPosition = mainCamera.transform.position;
        Vector3 directionToNPC = npcHeadTarget.position - cameraPosition;
        float distanceToNPC = directionToNPC.magnitude;

        if (distanceToNPC > maxVisibilityDistance)
        {
            textComponent.enabled = false;
            return;
        }

        Vector3 screenPosition = mainCamera.WorldToScreenPoint(npcHeadTarget.position);

        if (screenPosition.z < 0)
        {
            textComponent.enabled = false;
            return;
        }

        if (Physics.Raycast(cameraPosition, directionToNPC.normalized, out RaycastHit hit, distanceToNPC - 0.1f))
        {
            if (!hit.transform.IsChildOf(npcHeadTarget.root))
            {
                textComponent.enabled = false;
                return;
            }
        }

        textComponent.enabled = true;
        rectTransform.position =  new Vector2(screenPosition.x, screenPosition.y) + screenOffset;
    }
}
