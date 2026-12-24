using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum QuantifierType
{
    Split,
    Remove
}
public class Quantifier : MonoBehaviour
{
    public static Quantifier Instance;

    [Header("UI References")]
    public GameObject quantifierUI;
    public TMPro.TMP_InputField quantity;
    public UnityEngine.UI.Image itemIcon;
    public TMPro.TMP_Text itemNameText;
    public TMPro.TMP_Text confirmButtonText;

    private int currentItemIndex;
    private QuantifierType mode;

    public bool isQuantifierOpen = false;

    private void Awake()
    {
        quantifierUI.SetActive(false);
        isQuantifierOpen = false;
        Instance = this;
    }

    public void openQuantifier(int index, QuantifierType inputMode, string itemName, Sprite icon)
    {
        currentItemIndex = index;
        mode = inputMode;
        itemNameText.text = itemName;
        itemIcon.sprite = icon;
        confirmButtonText.text = mode == QuantifierType.Split ? "Split" : "Remove";
        quantity.text = "1";

        quantifierUI.SetActive(true);
        isQuantifierOpen = true;
    }
    public void closeQuantifier() {
        quantifierUI.SetActive(false);
        isQuantifierOpen = false;
    }
    public void confirmAction()
    {
        if (int.TryParse(quantity.text, out int amount))
        {
            if (amount <= 0) return;

            InventoryItem item = InventoryManager.Instance.inventoryData[currentItemIndex];

            int finalAmount = Mathf.Min(amount, item.getAmount);

            switch (mode)
            {
                case QuantifierType.Split:
                    if (finalAmount < item.getAmount)
                    {
                        InventoryManager.Instance.splitStack(currentItemIndex, finalAmount);
                    }
                    break;
                case QuantifierType.Remove:
                    InventoryManager.Instance.removeItemAt(currentItemIndex, amount);
                    break;
            }
            closeQuantifier();
        }
    }
}
