using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CraftableUI : MonoBehaviour
{
    public static CraftableUI Instance;

    [Header("UI Configuration")]
    [SerializeField]private GameObject craftableUI;
    [SerializeField]private GameObject craftableContainerUI;
    [SerializeField]private Transform craftablePanel;

    private List<CraftableSlotUI> craftableSlots = new List<CraftableSlotUI>();

    public bool isCraftableUIOpen = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        closeCraftingUI();
    }

    private void Update()
    {
        if (CraftingPageUI.Instance.isCraftingEnabled())
        {
            return;
        }
        if (isCraftableUIOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            closeCraftingUI();
        }
    }

    public void populateCraftingList(Dictionary<string, Craftables> craftingDictionary)
    {
        foreach (Transform child in craftablePanel)
        {
            Destroy(child.gameObject);
        }

        foreach (KeyValuePair<string, Craftables> entry in craftingDictionary)
        {
            Craftables craftable = entry.Value;

            GameObject newSlot = Instantiate(craftableContainerUI, craftablePanel);

            CraftableSlotUI slotUI = newSlot.GetComponent<CraftableSlotUI>();

            slotUI.UpdateSlot(craftable);
        }
    }

    public void ToggleCraftableUI()
    {
        isCraftableUIOpen = !isCraftableUIOpen;
        craftableUI.SetActive(isCraftableUIOpen);
        SetCursorState(isCraftableUIOpen);
        GameEvents.TriggerUITurnOff(isCraftableUIOpen);
        InventoryUI.Instance?.SelectorStateController(false);
        if (isCraftableUIOpen)
        {
            populateCraftingList(CraftableDatabase.Instance.getDictionary());
        }
    }

    private void SetCursorState(bool craftingUIOpen)
    {
        if (craftingUIOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0f;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f; 
            Cursor.visible = false;
        }
    }

    public void closeCraftingUI()
    {
        isCraftableUIOpen = false;
        craftableUI.SetActive(false);
        SetCursorState(false);

        GameEvents.TriggerUITurnOff(isCraftableUIOpen);
    }
}
