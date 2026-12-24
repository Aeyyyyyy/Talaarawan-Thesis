using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CraftableSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]private Image craftableImage;
    [SerializeField]private TextMeshProUGUI craftableNameText;
    [SerializeField]private GameObject craftablePrefab;
    [SerializeField]private GameObject craftingPageUI;
    public int slotIndex;
    public Craftables storedCraftable;

    public void UpdateSlot(Craftables craftable)
    {
        storedCraftable = craftable;
        Item itemData = ItemDatabase.Instance.GetItem(craftable.getCraftableID);
        if (itemData != null)
        {
            craftableImage.sprite = itemData.getItemIcon;
            craftableNameText.text = itemData.getItemName;
        }
    }
    public void OnPointerClick(PointerEventData evenData)
    {
        if (storedCraftable != null)
        {
            CraftingPageUI.Instance.openCraftingPage(storedCraftable);
        }
    }
}
