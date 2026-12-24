using UnityEngine;

public class TradableManager : MonoBehaviour
{
    public static TradableManager Instance;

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

    public void ExecuteTrade(string id)
    {
        Tradables tradables = TradableDatabase.Instance.getTradable(id);
        
        if(tradables == null || !canAfford(tradables))
        {
            return;
        }

        if (!InventoryManager.Instance.HasEmptySlot())
        {
            return;
        }

        foreach (var cost in tradables.TradeOutItems)
        {
            Item item = ItemDatabase.Instance.GetItem(cost.tradeIn);
            InventoryManager.Instance.RemoveItem(item.getItemID, cost.quantity);
        }

        if (InventoryManager.Instance.AddItem(id, tradables.Quantity))
        {
            GameEvents.TriggerQuestAction(GoalType.Harvest, id, tradables.Quantity);
            GameEvents.TriggerQuestAction(GoalType.Trade, id, tradables.Quantity);
        }

        TradableUI.Instance.PopulateTradingList();
    }

    public bool canAfford(Tradables tradables)
    {
        foreach (var cost in tradables.TradeOutItems)
        {
            Item item = ItemDatabase.Instance.GetItem(cost.tradeIn);
            if (InventoryManager.Instance.getItemAmount(item.getItemID) < cost.quantity)
            {
                return false;
            }
        }
        return true;
    }
}
