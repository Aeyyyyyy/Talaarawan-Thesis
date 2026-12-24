using UnityEngine;
using UnityEngine.UI;

public class ZoomInRecordImage : MonoBehaviour
{
    public static ZoomInRecordImage Instance { get; private set; }

    [SerializeField] private GameObject zoomInImagePanel;
    [SerializeField] private Image image;

    public bool isActive => zoomInImagePanel.activeSelf;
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

    private void Start()
    {
        if(zoomInImagePanel != null)
        {
            zoomInImagePanel.SetActive(false);
        }
    }

    public void ShowImage(Sprite image)
    {
        zoomInImagePanel.SetActive(true);
        this.image.sprite = image;
    }

    public void ClosePanel()
    {
        zoomInImagePanel.SetActive(false);
    }
}
