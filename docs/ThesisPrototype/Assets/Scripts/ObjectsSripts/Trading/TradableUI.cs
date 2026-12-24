using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TradableUI : MonoBehaviour
{
    public static TradableUI Instance;

    [Header("References")]
    [SerializeField] private GameObject tradableUI;
    [SerializeField] private GameObject tradeOutSlotPrefab;
    [SerializeField] private GameObject tradeOutPanel;
    [SerializeField] private Button tradeButton;
    [SerializeField] private GameObject tradeInPanel;
    [SerializeField] private GameObject tradeInSlotPrefab;
    [SerializeField] private TextMeshProUGUI outputName;

    private List<TradeOutSlot> tradeOutSlots = new List<TradeOutSlot>();
    
    public bool isTradableUIOpen = false;

    private void Awake()
    {
        if(Instance == null)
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
        closeTradeUI();
        tradeButton.interactable = false;
        tradeButton.onClick.RemoveAllListeners();
    }

    public void PopulateTradingList()
    {
        ClearTradingList();

        Tradables[] allRecipes = TradableDatabase.Instance.GetAllTradables();

        foreach (Tradables recipe in allRecipes)
        {
            GameObject slotObj = Instantiate(tradeOutSlotPrefab, tradeOutPanel.transform);
            TradeOutSlot slot = slotObj.GetComponent<TradeOutSlot>();

            Item itemData = ItemDatabase.Instance.GetItem(recipe.TradableID);

            if (slot != null && itemData != null)
            {
                slot.UpdateTradeOuts(itemData, tradeButton, tradeInPanel, tradeInSlotPrefab, outputName);
                tradeOutSlots.Add(slot);
            }
        }
    }

    public void ClearTradingList()
    {
        foreach (var slot in tradeOutSlots)
        {
            if (slot != null) Destroy(slot.gameObject);
        }
        tradeOutSlots.Clear();
    }

    public void openTradeUI()
    {
        isTradableUIOpen = true;
        tradableUI.SetActive(true);
        SetCursorState(true);
        GameEvents.TriggerUITurnOff(tradableUI);
        InventoryUI.Instance.SelectorStateController(false);
        PopulateTradingList();
    }

    public void closeTradeUI()
    {
        isTradableUIOpen = false;
        tradableUI.SetActive(false);
        bool checkForUI = UIStateChecker.IsAnyUIActive();
        Debug.Log("Is any UI active? " + checkForUI);
        GameEvents.TriggerUITurnOff(checkForUI);
        SetCursorState(false);
    }

    public void SetCursorState(bool isUIOpen)
    {
        if (isUIOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
