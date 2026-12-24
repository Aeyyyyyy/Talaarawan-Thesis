using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CraftingPageUI : MonoBehaviour
{
    [SerializeField]private GameObject craftablePageUI;
    [SerializeField]private Transform craftableRecipePanel;
    [SerializeField]private GameObject craftableRecipePrefab;
    [SerializeField]private TextMeshProUGUI itemName;
    [SerializeField]private Image itemImage;
    [SerializeField]private Button craftButton;

    public static CraftingPageUI Instance;

    public Craftables currentCraftable { get; private set; }
    private void Start()
    {
        Instance = this;
        craftablePageUI.SetActive(false);
    }
    private void Update()
    {
        if (craftablePageUI.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            craftablePageUI.SetActive(false);
        }
    }
    public void openCraftingPage(Craftables craftables)
    {
        craftablePageUI.SetActive(true);
        currentCraftable = craftables;

        Item itemData = ItemDatabase.Instance.GetItem(craftables.getCraftableID);
        if (itemData != null)
        {
            itemName.text = itemData.getItemName;
            itemImage.sprite = itemData.getItemIcon;
        }

        foreach (Transform child in craftableRecipePanel)
        {
            Destroy(child.gameObject);
        }

        bool hasValidRecipe = true;

        foreach (var ingredient in craftables.getIngredients)
        {
            GameObject slotObj = Instantiate(craftableRecipePrefab, craftableRecipePanel);
            RecipeSlotUI slotUI = slotObj.GetComponent<RecipeSlotUI>();

            slotUI.SetupRecipeSlot(ingredient.getInputID, ingredient.getInputAmount);

            if (InventoryManager.Instance.getItemAmount(ingredient.getInputID)<ingredient.getInputAmount)
            {
                hasValidRecipe = false;
            }
        }
        craftButton.interactable = hasValidRecipe;
    }
    public void closeCraftingPage()
    {
        craftablePageUI.SetActive(false);
    }

    public void onCraftButtonPressed()
    {
        if (craftButton.interactable)
        {
            CraftingManager.instance.craftItem(currentCraftable);
            closeCraftingPage();
        }
    }

    public bool isCraftingEnabled() 
    {
        return craftablePageUI.activeSelf;
    }
}
