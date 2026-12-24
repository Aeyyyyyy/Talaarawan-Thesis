using UnityEngine;

public class ActionMenu : MonoBehaviour
{
    public static ActionMenu Instance;
    public GameObject actionMenuUI;
    private int currentItemIndex;
    private bool isMenuOpen = false;

    private void Awake()
    {
        Instance = this;
    }
    public void OpenActionMenu(int itemIndex, Vector2 position)
    {
        currentItemIndex = itemIndex;
        actionMenuUI.transform.position = position;
        toggleActionMenu();
    }

    public void removeItem()
    {
        InventoryItem currentItem = InventoryManager.Instance.inventoryData[currentItemIndex];
        InventoryManager.Instance.removeItemAt(currentItemIndex, currentItem.getAmount);
        actionMenuUI.SetActive(false);
        InventoryManager.Instance.debugSummary();
    }
    public void toggleActionMenu()
    {
        isMenuOpen = !isMenuOpen;
        actionMenuUI.SetActive(isMenuOpen);
    }
    private void PrepareAndOpenQuantifier(QuantifierType type)
    {
        string id = InventoryManager.Instance.inventoryData[currentItemIndex].getItemID;
        var itemData = ItemDatabase.Instance.GetItem(id);

        toggleActionMenu();

        Quantifier.Instance.openQuantifier(
            currentItemIndex,
            type,
            itemData.getItemName,
            itemData.getItemIcon
        );
    }
    public void splitOnClick()
    {
        PrepareAndOpenQuantifier(QuantifierType.Split);
    }
    public void removeOnClick()
    {
        PrepareAndOpenQuantifier(QuantifierType.Remove);
    }
}
