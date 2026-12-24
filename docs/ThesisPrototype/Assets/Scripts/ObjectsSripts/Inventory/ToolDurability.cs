using UnityEngine;

public class ToolDurability : MonoBehaviour
{
    [Header("Data")]
    public Attribute durability;

    private int linkedSlotIndex;
    private InventoryItem linkedInventoryData;

    public void Initialize(int slotIndex, InventoryItem data, float maxDurability)
    {
        linkedSlotIndex = slotIndex;
        linkedInventoryData = data;

        durability.MaxValue = maxDurability;

        durability.CurrentValue = data.durability;
    }

    public void UseTool(float damageAmount = 1f)
    {
        durability.CurrentValue -= damageAmount;

        linkedInventoryData.durability = durability.CurrentValue;

        Debug.Log($"Tool durability: {durability.CurrentValue}/{durability.MaxValue}");

        InventoryUI.Instance.RefreshSlot(linkedSlotIndex);

        if (durability.CurrentValue <= 0)
        {
            BreakTool();
        }
    }

    public void BreakTool()
    {
        InventoryUI.Instance.ConsumeSelectedItem(1);
    }
}
