using UnityEngine;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager instance;
    void Start()
    {
        instance = this;
    }

    public void craftItem(Craftables craftables)
    {
        if (!canPlayerCraft(craftables))
        {
            Debug.Log("Player does not have enough ingredients to craft this item.");
            return;
        }

        foreach (var ingredient in craftables.getIngredients)
        {
           InventoryManager.Instance.RemoveItem(ingredient.getInputID, ingredient.getInputAmount);
        }

        InventoryManager.Instance.AddItem(craftables.getCraftableID, craftables.getOutputAmount);
        GameEvents.TriggerQuestAction(GoalType.Craft, craftables.getCraftableID, craftables.getOutputAmount);

        CraftingPageUI.Instance.openCraftingPage(craftables);
    }
    public bool canPlayerCraft(Craftables craftables)
    {
        foreach (var ingredient in craftables.getIngredients)
        {
            if (InventoryManager.Instance.getItemAmount(ingredient.getInputID) < ingredient.getInputAmount)
            {
                return false;
            }
        }
        return true;
    }
}
