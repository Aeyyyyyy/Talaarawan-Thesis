using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeSlotUI : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI amount;
    [SerializeField]private Image itemImage;

    public void SetupRecipeSlot(string itemID, int amountRequired)
    {
        Item itemData = ItemDatabase.Instance.GetItem(itemID);
        if (itemData != null)
        {
            itemImage.sprite = itemData.getItemIcon;
            amount.text = amountRequired.ToString();
        }
    }
}
