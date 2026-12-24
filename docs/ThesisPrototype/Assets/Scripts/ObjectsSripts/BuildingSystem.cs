using UnityEngine;

public class BuildingSystem : MonoBehaviour
{
    public static BuildingSystem Instance;

    [SerializeField] private float buildRange = 10f;
    [SerializeField] private float maxPlacementAngle = 45f;
    [SerializeField] private Vector3 overlapBoxScale = new Vector3(0.9f, 0.9f, 0.9f);
    [SerializeField] private LayerMask obstructionLayers;

    private GameObject previewGhost;
    private BuildingData currentBuildingData;
    private BuildingData lastBuildingData;
    private bool isPlacingValid = false;
    private MeshRenderer[] ghostRenderers;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        
    }

    public void ShowGhost(BuildingData data)
    {
        if (data == lastBuildingData && previewGhost != null)
        {
            return;
        }

        currentBuildingData = data;
        lastBuildingData = data;

        if (previewGhost != null)
        {
            Destroy(previewGhost);
        }
        previewGhost = Instantiate(data.GetGhostPrefab);

        ghostRenderers = previewGhost.GetComponentsInChildren<MeshRenderer>();

        if (previewGhost.TryGetComponent(out Collider col))
        {
            col.enabled = false;
        }
    }

    public void HideGhost()
    {
        if (previewGhost != null)
        {
            Destroy(previewGhost);
            lastBuildingData = null;
        }
        currentBuildingData = null;
    }

    public void UpdateGhostPosition(Vector3 origin, Vector3 direction)
    {
        if (previewGhost == null)
        {
            return;
        }

        Ray ray = new Ray(origin, direction);

        LayerMask allowLayer = currentBuildingData.GetAllowedLayers;

        if (Physics.Raycast(ray, out RaycastHit hit, buildRange, allowLayer))
        {
            previewGhost.SetActive(true);
            previewGhost.transform.position = hit.point;
            previewGhost.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            isPlacingValid = CheckPlacementValidity(hit);

            UpdateGhostCorrection(isPlacingValid);
        }
        else
        {
            previewGhost.SetActive(false);
            isPlacingValid = false;
        }
    }

    private void UpdateGhostCorrection(bool isValid)
    {
        if (ghostRenderers == null)
        {
            return;
        }

        Color ghostColor = isValid ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);

        foreach (var r in ghostRenderers)
        {
            r.material.color = ghostColor;
        }
    }

    private bool CheckPlacementValidity(RaycastHit hit)
    {
        float angle = Vector3.Angle(hit.normal, Vector3.up);
        if (angle > maxPlacementAngle)
        {
            return false;
        }

        Vector3 halfExtents = overlapBoxScale * 0.5f;

        Vector3 boxCenter = previewGhost.transform.position + Vector3.up * 0.5f;

        LayerMask buildableLayer = currentBuildingData.GetAllowedLayers;

        Collider[] colliders = Physics.OverlapBox(boxCenter, halfExtents, previewGhost.transform.rotation, obstructionLayers, QueryTriggerInteraction.Ignore);

        return colliders.Length == 0;
    }

    public bool TryBuild()
    {
        if (previewGhost == null || !previewGhost.activeSelf || !isPlacingValid)
        {
            Debug.Log("Invalid placement");
            return false;
        }

        Instantiate(currentBuildingData.GetStructurePrefab, previewGhost.transform.position, previewGhost.transform.rotation);

        GameEvents.TriggerQuestAction(GoalType.Build, currentBuildingData.GetItemID, 1);

        HideGhost();
        return true;
    }
}
