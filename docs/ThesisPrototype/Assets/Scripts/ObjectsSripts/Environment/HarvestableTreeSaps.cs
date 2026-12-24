using UnityEngine;

public class HarvestableTreeSaps : MonoBehaviour
{
    public string treeId;
    [SerializeField] private string itemId;
    [SerializeField] private int initialAmountToHarvest = 1;
    [SerializeField] private float dailyIterationAmount = 0.1f;
    [SerializeField] private GameObject readyToHarvestModel;
    [SerializeField] private GameObject HarvestedModel;
    [SerializeField] private int daysToReady = 1;

    private int currentDay = 0;
    public bool isReadyToHarvest = true;
    private string universalId => treeId.Split('_')[0];

    private void OnEnable()
    {
        GameEvents.newDayStart += AdvanceDay;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= AdvanceDay;

        UnregisterAll();
    }

    private void Start()
    {
        if (GameSessionData.isNewGame)
        {
            ResetTree();
        }
        else
        {
            UpdateRegistrationState();
        }
    }

    public void Harvest()
    {
        Debug.Log($"Harvesting tree with ID: {treeId}");

        int finalAmount = initialAmountToHarvest + Mathf.FloorToInt(currentDay * dailyIterationAmount);

        if (InventoryManager.Instance.AddItem(itemId, finalAmount))
        {
            GameEvents.TriggerQuestAction(GoalType.Harvest, universalId, finalAmount);
            GameEvents.TriggerQuestAction(GoalType.Gather, itemId, finalAmount);
            WaterfallAnnouncer.Instance?.Announce($"Harvested {finalAmount} sap(s) and added to inventory.");
            DeactivateTree();
        }
        else
        {
            WaterfallAnnouncer.Instance?.Announce($"Inventory full, could not add item.");
        }
    }

    public void AdvanceDay()
    {
        currentDay++;
        if (!isReadyToHarvest)
        {
            if (currentDay >= daysToReady)
            {
                ResetTree();
            }
        }
    }

    private void ResetTree()
    {
        currentDay = 0;
        isReadyToHarvest = true;
        readyToHarvestModel.SetActive(true);
        HarvestedModel.SetActive(false);
    }

    private void DeactivateTree()
    {
        isReadyToHarvest = false;
        currentDay = 0;
        readyToHarvestModel.SetActive(false);
        HarvestedModel.SetActive(true);
    }

    public SapTreeSaveData GetSaveData()
    {
        return new SapTreeSaveData
        {
            treeId = treeId,
            currentDay = currentDay,
            isReadyToHarvest = isReadyToHarvest
        };
    }

    public void LoadFromSaveData(SapTreeSaveData saveData)
    {
        treeId = saveData.treeId;
        currentDay = saveData.currentDay;
        isReadyToHarvest = saveData.isReadyToHarvest;
        if (isReadyToHarvest)
        {
            readyToHarvestModel.SetActive(true);
            HarvestedModel.SetActive(false);
        }
        else
        {
            readyToHarvestModel.SetActive(false);
            HarvestedModel.SetActive(true);
        }
    }

    private void RegisterAll()
    {
        if (ObjectRegistry.Instance == null) return;

        if (!string.IsNullOrEmpty(treeId)) ObjectRegistry.Register(treeId, transform);
        if (!string.IsNullOrEmpty(itemId)) ObjectRegistry.Register(itemId, transform);
    }

    private void UnregisterAll()
    {
        if (ObjectRegistry.Instance == null) return;

        if (!string.IsNullOrEmpty(treeId)) ObjectRegistry.Unregister(treeId, transform);
        if (!string.IsNullOrEmpty(itemId)) ObjectRegistry.Unregister(itemId, transform);
    }

    private void UpdateRegistrationState()
    {
        if (isReadyToHarvest)
        {
            RegisterAll();
        }
        else
        {
            UnregisterAll();
        }
    }
}
