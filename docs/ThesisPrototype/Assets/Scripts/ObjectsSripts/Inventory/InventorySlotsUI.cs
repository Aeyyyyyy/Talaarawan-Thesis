using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotsUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]private Image iconImage;
    [SerializeField]private TextMeshProUGUI amountText;
    public int slotIndex;

    [Header("Durability UI")]
    [SerializeField] private GameObject durabilityParent;
    [SerializeField] private Image durabilityFill;
    [SerializeField] private Color highDurColor = Color.green;
    [SerializeField] private Color lowDurColor = Color.red;

    private void OnDisable()
    {
        if (iconImage != null) iconImage.color = Color.white;
        if (ItemToolTip.Instance != null) ItemToolTip.Instance.HideTooltip();
    }

    public void UpdateSlot(InventoryItem item)
    {
        //Checks if the slot has an item if not it clears the slot visuals
        if (item == null || string.IsNullOrEmpty(item.getItemID))
        {
            ClearSlot();
            return;
        }

        Item visualData = ItemDatabase.Instance.GetItem(item.getItemID);

        if (visualData == null)
        {
            ClearSlot();
            return;
        }
        //If items is found it will update the visuals
        iconImage.sprite = visualData.getItemIcon;
        iconImage.enabled = true;
        amountText.text = item.getAmount > 1 ? item.getAmount.ToString() : "";
        amountText.enabled = true;

        if (visualData.getCanBreak)
        {
            durabilityParent.SetActive(true);

            float max = visualData.getMaxDurability > 0 ? visualData.getMaxDurability : 1;
            float fillAmount = Mathf.Clamp01(item.durability / max);
            Debug.Log($"Item: {visualData.getItemName} | Durability: {item.durability} | Max: {visualData.getMaxDurability} | Fill: {fillAmount}");
            durabilityFill.fillAmount = fillAmount;

            durabilityFill.color = Color.Lerp(lowDurColor, highDurColor, fillAmount);
        }
        else
        {
            durabilityParent.SetActive(false);
        }
    }

    public void ClearSlot()
    {
        // Clear the slot visuals
        iconImage.sprite = null;
        iconImage.enabled = false;
        amountText.text = "";
        durabilityParent.SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Stops the drag if the slot is empty
        if (InventoryManager.Instance.inventoryData[slotIndex] == null) return;

        ItemToolTip.Instance.HideTooltip();

        //if it found something it will continue to function normally
        InventoryDragController.Instance.StartDrag(slotIndex, iconImage.sprite);
        iconImage.color = new Color(1, 1, 1, 0.5f);
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Makes the dragged item follow the mouse cursor
        InventoryDragController.Instance.UpdateDragPosition(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //Updates the visuals after the drag ends
        InventoryDragController.Instance.EndDrag();
        iconImage.color = Color.white;
    }

    public void OnDrop(PointerEventData eventData)
    {
        int fromIndex = InventoryDragController.Instance.originalSlotIndex;
        int toIndex = this.slotIndex;

        if (fromIndex == toIndex) return;

        InventoryItem draggedItem = InventoryManager.Instance.inventoryData[fromIndex];
        InventoryItem targetItem = InventoryManager.Instance.inventoryData[toIndex];

        if (targetItem != null && draggedItem != null && draggedItem.getItemID == targetItem.getItemID)
        {
            InventoryManager.Instance.TryStackItems(fromIndex, toIndex);
        }
        else
        {
            InventoryManager.Instance.SwapItems(fromIndex, toIndex);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Checks if the right mouse button was clicked and if the slot has an item in it
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            InventoryItem item = InventoryManager.Instance.inventoryData[slotIndex];
            if (item != null && !string.IsNullOrEmpty(item.getItemID))
            {
                Vector2 clickPosition = eventData.position;
                ActionMenu.Instance.OpenActionMenu(slotIndex, clickPosition);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (InventoryDragController.Instance != null && InventoryDragController.Instance.isDragging) return;

        InventoryItem item = InventoryManager.Instance.inventoryData[slotIndex];
        if (item != null && !string.IsNullOrEmpty(item.getItemID))
        {
            ItemToolTip.Instance.ShowTooltip(item.getItemID, transform.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ItemToolTip.Instance.HideTooltip();
    }
}