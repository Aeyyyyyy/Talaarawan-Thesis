using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemToolTip : MonoBehaviour
{
    public static ItemToolTip Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;
    [SerializeField] private RectTransform toolTipRect;

    [SerializeField] private Vector2 offset = new Vector2(0f, -10f);

    private Canvas parentCanvas;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        if (toolTipRect == null) toolTipRect = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();

        HideTooltip();
    }

    public void ShowTooltip(string itemid, Vector3 slotWorldPosition)
    {
        if (string.IsNullOrEmpty(itemid)) return;

        Item item = ItemDatabase.Instance.GetItem(itemid);
        if (item == null) return;

        if(itemNameText != null) itemNameText.text = item.getItemName;
        if(itemDescriptionText != null) itemDescriptionText.text = item.getItemDescription;

        gameObject.SetActive(true);

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(toolTipRect);

        PositionToolTip(slotWorldPosition);
    }

    public void HideTooltip()
    {
        gameObject.SetActive(false);
    }

    private void PositionToolTip(Vector3 slotWorldPosition)
    {
        Vector2 slotScreenPos;

        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            slotScreenPos = RectTransformUtility.WorldToScreenPoint(parentCanvas.worldCamera, slotWorldPosition);
        }
        else
        {
            slotScreenPos = slotWorldPosition;
        }

        Vector2 targetPos = slotScreenPos + offset;
        Vector2 pivot = new Vector2(0.5f, 1f);

        if (targetPos.y - toolTipRect.rect.height < 0f)
        {
            pivot.y = 0f;
            targetPos = slotScreenPos - offset;
        }

        toolTipRect.pivot = pivot;

        float halfWidth = toolTipRect.rect.width * toolTipRect.lossyScale.x * 0.5f;
        targetPos.x = Mathf.Clamp(targetPos.x, halfWidth, Screen.width - halfWidth);

        toolTipRect.position = targetPos;
    }
}
