using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TradeInSlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI amountText;

    public void UpdateTradeIns(TradeOutItems cost)
    {
        if (cost == null || cost.tradeIn == null)
        {
            ClearSlot();
            return;
        }
        Item visualData = ItemDatabase.Instance.GetItem(cost.tradeIn); ;
        if (visualData != null)
        {
            int playerCurrentAmount = InventoryManager.Instance.getItemAmount(visualData.getItemID);
            iconImage.sprite = visualData.getItemIcon;
            iconImage.enabled = true;
            amountText.text = $"{playerCurrentAmount} / {cost.quantity}";
            if (playerCurrentAmount < cost.quantity)
            {
                amountText.color = Color.red; 
            }
            else
            {
                amountText.color = Color.black;
            }
            amountText.enabled = true;
        }
    }

    private void ClearSlot()
    {
        iconImage.sprite = null;
        iconImage.enabled = false;
        amountText.text = null;
        amountText.enabled = false;
    }
}