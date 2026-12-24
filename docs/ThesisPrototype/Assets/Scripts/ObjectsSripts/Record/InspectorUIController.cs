using TMPro;
using UnityEngine;

public class InspectorUIController : MonoBehaviour
{
    public static InspectorUIController Instance;

    [SerializeField] private GameObject inspectionPanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI categoryText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogWarning("Multiple instances of InspectorUIController detected. Destroying duplicate.");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HideInInspector();
    }

    public void ShowInspection(Records record)
    {
        if (record == null) return;
        nameText.text = record.getRecordName;
        descriptionText.text = record.getRecordDescription;
        categoryText.text = record.getRecordCategory;

        inspectionPanel.SetActive(true);
    }

    public void HideInInspector()
    {
        inspectionPanel.SetActive(false);
    }
}
