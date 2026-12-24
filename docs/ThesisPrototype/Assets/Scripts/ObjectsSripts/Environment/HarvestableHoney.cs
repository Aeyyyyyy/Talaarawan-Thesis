using UnityEngine;

public class HarvestableHoney : MonoBehaviour
{
    public string honeyId;
    [SerializeField] private string itemId = "item_honey";
    [SerializeField] private string waxId = "item_bees_wax";
    [SerializeField] private int initialAmountToHarvest = 1;
    [SerializeField] private float dailyIterationAmount = 0.1f;
    [SerializeField] private GameObject readyToHarvestModel;
    [SerializeField] private GameObject HarvestedModel;
    [SerializeField] private int daysToReady = 1;

    private int currentDay = 0;
    public bool isReadyToHarvest = true;
    private string universalId => honeyId.Split('_')[0];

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
        Debug.Log($"Harvesting tree with ID: {honeyId}");

        int finalAmount = initialAmountToHarvest + Mathf.FloorToInt(currentDay * dailyIterationAmount);

        bool honeyAdded = InventoryManager.Instance.AddItem(itemId, finalAmount);
        if (honeyAdded)
        {
            bool waxAdded = InventoryManager.Instance.AddItem(waxId, finalAmount);
            if (waxAdded)
            {
                GameEvents.TriggerQuestAction(GoalType.Harvest, universalId, finalAmount);
                GameEvents.TriggerQuestAction(GoalType.Gather, itemId, finalAmount);
                GameEvents.TriggerQuestAction(GoalType.Gather, waxId, finalAmount);
                DeactivateTree();
            }
            else
            {
                InventoryManager.Instance.RemoveItem(itemId, finalAmount);
                WaterfallAnnouncer.Instance?.Announce($"Inventory full, could not add item.");
                Debug.LogWarning("Inventory full! Could not fit the wax, harvest canceled.");
            }
        }
        else
        {
            WaterfallAnnouncer.Instance?.Announce($"Inventory full, could not add item.");
            Debug.LogWarning("Inventory full! Could not harvest honey.");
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
        RegisterAll();
    }

    private void DeactivateTree()
    {
        isReadyToHarvest = false;
        currentDay = 0;
        readyToHarvestModel.SetActive(false);
        HarvestedModel.SetActive(true);
        RegisterAll();
    }

    public HoneySaveData GetSaveData()
    {
        return new HoneySaveData
        {
            honeyId = honeyId,
            currentDay = currentDay,
            isReadyToHarvest = isReadyToHarvest
        };
    }

    public void LoadFromSaveData(HoneySaveData saveData)
    {
        honeyId = saveData.honeyId;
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

        if (!string.IsNullOrEmpty(honeyId)) ObjectRegistry.Register(honeyId, transform);
        if (!string.IsNullOrEmpty(itemId)) ObjectRegistry.Register(itemId, transform);
        if (!string.IsNullOrEmpty(waxId)) ObjectRegistry.Register(waxId, transform);
    }

    private void UnregisterAll()
    {
        if (ObjectRegistry.Instance == null) return;

        if (!string.IsNullOrEmpty(honeyId)) ObjectRegistry.Unregister(honeyId, transform);
        if (!string.IsNullOrEmpty(itemId)) ObjectRegistry.Unregister(itemId, transform);
        if (!string.IsNullOrEmpty(waxId)) ObjectRegistry.Unregister(waxId, transform);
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
