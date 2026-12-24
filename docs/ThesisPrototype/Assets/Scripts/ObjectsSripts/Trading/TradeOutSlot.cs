using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
public class TradeOutSlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI tradableName;
    [SerializeField] private Button selectButton;
    [SerializeField] private Button tradeButton;
    [SerializeField] private GameObject tradeRequirementsContainer;
    [SerializeField] private GameObject tradeInSlotPrefab;
    [SerializeField] private TextMeshProUGUI outputName;
    private List<TradeInSlot> tradeInSlot = new List<TradeInSlot>();
    private string currentTradableID;
    public void UpdateTradeOuts(Item item, Button tradeBTN, GameObject tradeInPanel, GameObject tradeInPrefab, TextMeshProUGUI outName)
    {
        if (item == null || string.IsNullOrEmpty(item.getItemID))
        {
            ClearSlot();
            return;
        }
        Item visualData = ItemDatabase.Instance.GetItem(item.getItemID);
        if (visualData != null)
        {
            currentTradableID = item.getItemID;
            tradeButton = tradeBTN;
            tradeRequirementsContainer = tradeInPanel;
            tradeInSlotPrefab = tradeInPrefab;
            outputName = outName;
            iconImage.sprite = visualData.getItemIcon;
            iconImage.enabled = true;
            tradableName.text = visualData.getItemName;
            tradableName.enabled = true;
            outputName.text = visualData.getItemName;
            outputName.enabled = true;

            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => onPrefabSelection());
        }
    }

    private void ClearSlot()
    {
        iconImage.sprite = null;
        iconImage.enabled = false;
        tradableName.text = null;
        tradableName.enabled = false;
    }

    public void onPrefabSelection()
    {
        UpdateButton(currentTradableID);
        ShowTradeRequirements(currentTradableID);
    }
    public void UpdateButton(string tradeableID)
    {
        Tradables recipe = TradableDatabase.Instance.getTradable(tradeableID);
        bool canAfford = true;

        foreach (var cost in recipe.TradeOutItems)
        {
            if (InventoryManager.Instance.getItemAmount(cost.tradeIn) < cost.quantity)
            {
                canAfford = false;
                break;
            }
        }

        tradeButton.interactable = canAfford;

        tradeButton.onClick.RemoveAllListeners();

        if (canAfford)
        {
            tradeButton.onClick.AddListener(() => TradableManager.Instance.ExecuteTrade(tradeableID));
            tradeButton.onClick.AddListener(() => ShowTradeRequirements(tradeableID));
            tradeButton.onClick.AddListener(() => UpdateButton(tradeableID));
        }
    }

    public void ShowTradeRequirements(string tradablesID)
    {
        Tradables recipe = TradableDatabase.Instance.getTradable(tradablesID);

        if (recipe != null)
        {
            ClearTradeInPanel();

            Item resultItem = ItemDatabase.Instance.GetItem(tradablesID);

            if (resultItem != null)
            {
                outputName.text = resultItem.getItemName;
                outputName.enabled = true;
            }
            else
            {
                outputName.text = "Unknown Item";
                Debug.LogWarning($"Trade Recipe {tradablesID} points to an Item ID that doesn't exist!");
            }

            foreach (var cost in recipe.TradeOutItems)
            {
                GameObject newCost = Instantiate(tradeInSlotPrefab, tradeRequirementsContainer.transform);
                
                TradeInSlot tradeSlot = newCost.GetComponent<TradeInSlot>();

                tradeSlot.UpdateTradeIns(cost);
            }
        }
    }

    public void ClearTradeInPanel()
    {
        foreach (Transform child in tradeRequirementsContainer.transform)
        {
            Destroy(child.gameObject);
        }
    }
}