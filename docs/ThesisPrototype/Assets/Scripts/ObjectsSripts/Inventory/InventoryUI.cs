using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("Slot Configuration")]
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform hotbarContainer;
    [SerializeField] private Transform inventoryContainer;
    [SerializeField] private GameObject inventoryBackground;
    
    [Header("Slot Counts")]
    [SerializeField] private int hotbarSlotCount = 7;
    [SerializeField] private int inventorySlotCount = 27;

    [Header("References")]
    [SerializeField] private GameObject inventoryPanel;

    private List<InventorySlotsUI> uiSlots = new List<InventorySlotsUI>();
    public bool isInventoryOpen = false;
    PlayerAttack playerAttack;

    private void Awake()
    {
        Instance = this;
        playerAttack = Object.FindAnyObjectByType<PlayerAttack>();
        GenerateSlots();
    }
    private void Update()
    {
        if (inventoryContainer.gameObject.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }
    }
    private void OnEnable()
    {
        GameEvents.UITurnUpdated += SelectorState;
    }

    private void OnDisable()
    {
        GameEvents.UITurnUpdated -= SelectorState;
    }

    private void Start()
    {
        SetInventoryActive(false);
        ActionMenu.Instance.actionMenuUI.SetActive(false);
        Refresh();

        SelectorStateController(false);

        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[InventoryUI] Initialized, but no GameInitializer found in this scene.");
        }
    }

    private void GenerateSlots()
    {
        uiSlots.Clear();

        // Generate Hotbar Slots
        for (int i = 0; i < hotbarSlotCount; i++)
        {
            //finds the slot prefab and the hotbar container
            GameObject slotObj = Instantiate(slotPrefab, hotbarContainer);
            //gives slot name and indexes for easier debugging
            slotObj.name = $"HotbarSlot_{i}";
            //Get the SlotsUI and makes sure all components are assigned and exist
            InventorySlotsUI slot = slotObj.GetComponent<InventorySlotsUI>();
            
            //checks if the prefab is assigned correctly
            if (slot != null)
            {
                slot.slotIndex = i;
                uiSlots.Add(slot);
            }
            else
            {
                Debug.LogError("Slot prefab is missing InventorySlotsUI component!");
            }
        }

        // Generate Inventory Slots
        for (int i = 0; i < inventorySlotCount; i++)
        {
            //finds the slot prefab and the inventory container
            GameObject slotObj = Instantiate(slotPrefab, inventoryContainer);
            //gives slot name and indexes for easier debugging
            slotObj.name = $"InventorySlot_{hotbarSlotCount + i}";
            //Get the SlotsUI and makes sure all components are assigned and exist
            InventorySlotsUI slot = slotObj.GetComponent<InventorySlotsUI>();
            
            if (slot != null)
            {
                slot.slotIndex = hotbarSlotCount + i;
                uiSlots.Add(slot);
            }
            else
            {
                Debug.LogError("Slot prefab is missing InventorySlotsUI component!");
            }
        }
    }

    // Receives the input from the player
    public void OnInventoryToggle(InputAction.CallbackContext context)
    {
        if (UIStateChecker.IsAnyUIActive() && !isInventoryOpen)
        {
            return;
        }
        if (context.started)
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        //flips the state of the inventory
        isInventoryOpen = !isInventoryOpen;
        SetInventoryActive(isInventoryOpen);
        //locks and unlocks the cursor based on the inventory state
        SetCursorState(isInventoryOpen);
        ActionMenu.Instance.actionMenuUI.SetActive(false);
        GameEvents.TriggerUITurnOff(isInventoryOpen);
    }

    private void SetInventoryActive(bool active)
    {
        //state checker for the inventory panel
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(active);
            inventoryBackground.SetActive(active);
        }
    }

    private void SetCursorState(bool inventoryOpen)
    {
        if (inventoryOpen)
        {
            // Unlock and show cursor when inventory is open
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f; // Pause the game when inventory is open
            Cursor.visible = true;
        }
        else
        {
            // Lock and hide cursor when inventory is closed (for gameplay)
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f; // Resume the game when inventory is closed    
            Cursor.visible = false;
        }
    }

    public void Refresh()
    {
        //checks if inventory manager exists
        if (InventoryManager.Instance == null) return;

        var data = InventoryManager.Instance.inventoryData;
        //updates all visuals of the slots
        for (int i = 0; i < uiSlots.Count; i++)
        {
            if (i < data.Count)
            {
                uiSlots[i].UpdateSlot(data[i]);
            }
        }
    }

    public void RefreshSlot(int index)
    {
        if (index >= 0 && index < uiSlots.Count)
        {
            uiSlots[index].UpdateSlot(InventoryManager.Instance.inventoryData[index]);

            if (index == selectedSlotIndex)
            {
                UpdateItemInHand();
            }
        }
    }

    /// <summary>
    /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////////// Hotbar Selection Logic
    /// </summary>

    [Header("Hotbar Visuals")]
    public RectTransform selectorHighlight;
    public Transform HoldPoint; // Position of where the equipped item will show up

    private int selectedSlotIndex = 0;

    //Input is set to return integer value
    public void OnHotbarPressed(InputAction.CallbackContext context)
    {
        if (InventoryUI.Instance.isInventoryOpen)
        {
            return;//prevents player from moving when inventory is open
        }
        if (context.performed)
        {
            //gets what key was pressed and take it as a string
            string keyName = context.control.name;
            //turn the string into an int
            if (int.TryParse(keyName, out int keyPressed))
            {
                // Convert key 1-7 to index 0-6
                SelectSlot(keyPressed - 1);
            }
        }
    }

    public void SelectSlot(int index)
    {
        if (UIStateChecker.IsAnyUIActive())
        {
            return;
        }

        SelectorStateController(true);

        //Hotbar is initialized first so the first indexes is 0
        //Checks if there is correct amount of slots
        if (index < 0 || index >= hotbarSlotCount) return;

        selectedSlotIndex = index;
        //moves the selector to highlight the selected slot
        if (selectorHighlight != null)
        {
            selectorHighlight.gameObject.SetActive(true);
            // Move to the position of the generated UI slot
            selectorHighlight.position = uiSlots[selectedSlotIndex].transform.position;
            //makes sure the selector is redered last so it will always be on top of the slot visuals
            selectorHighlight.SetAsLastSibling();
        }
        UpdateItemInHand();
    }

    public void UpdateItemInHand()
    {
        //Clear the current held item
        foreach (Transform child in HoldPoint)
        {
            Destroy(child.gameObject);
        }
        playerAttack.SetEquippedItemType(Item.ItemType.None);

        //gets data from the poco class InventoryItem
        InventoryItem itemData = InventoryManager.Instance.inventoryData[selectedSlotIndex];

        if (itemData != null && !string.IsNullOrEmpty(itemData.getItemID))
        {
            //gets data from the databse
            Item Data = ItemDatabase.Instance.GetItem(itemData.getItemID);
            //makes sure the item exist in the database then set the equipped item type in player attack script
            if (Data != null) {
                playerAttack.SetEquippedItemType(Data.getItemType, Data.getItemDamage);
            }

            if (Data != null && Data.getItemPrefab != null)
            {
                //spawns the item prefab on the holdpoint
                GameObject heldItem = Instantiate(Data.getItemPrefab, HoldPoint);

                // removes physics from item to make sure it doesnt interfere with the player and the environment
                if (heldItem.TryGetComponent(out Collider col)) col.enabled = false;
                if (heldItem.TryGetComponent(out Rigidbody rb)) rb.isKinematic = true;

                if (Data.getCanBreak && heldItem.TryGetComponent(out ToolDurability toolController))
                {
                    toolController.Initialize(selectedSlotIndex, itemData, Data.getMaxDurability);
                    playerAttack.currentTool = toolController;
                }
            }
        }
    }
    //sets the initial selected slot to be the first slot

    public Item GetSelectedItem()
    {
        InventoryItem data = InventoryManager.Instance.inventoryData[selectedSlotIndex];
        if (data != null && !string.IsNullOrEmpty(data.getItemID))
        {
            return ItemDatabase.Instance.GetItem(data.getItemID);
        }
        return null;
    }

    public void ConsumeSelectedItem(int amount)
    {
        InventoryManager.Instance.removeItemAt(selectedSlotIndex, amount);

        UpdateItemInHand();
        Refresh();
    }

    public bool HasItem(string itemId)
    {
        var inventory = InventoryManager.Instance.inventoryData;

        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i] != null && inventory[i].getItemID == itemId && InventoryManager.Instance.getItemAmount(inventory[i].getItemID) > 0)
            {
                return true;
            }
        }
        return false;
    }

    public void ConsumeItemByID(string itemId, int amount)
    {
        var inventory = InventoryManager.Instance.inventoryData;

        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i] != null && inventory[i].getItemID == itemId)
            {
                InventoryManager.Instance.removeItemAt(i, amount);

                if (i == selectedSlotIndex)
                {
                    UpdateItemInHand();
                }

                Refresh();
                return;
            }
        }
    }

    public void initializeSelector()
    {
        SelectSlot(0);
    }

    private void SelectorState(bool isActive)
    {
       SelectorStateController(false);
    }

    public void SelectorStateController(bool state)
    {
        if (state)
        {
            selectorHighlight.gameObject.SetActive(true);
        }
        else
        {
            selectorHighlight.gameObject.SetActive(false);
        }
    }
}