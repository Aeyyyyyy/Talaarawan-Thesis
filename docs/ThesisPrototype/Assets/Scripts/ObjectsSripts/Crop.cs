using Unity.VisualScripting;
using UnityEngine;

public class Crop : MonoBehaviour
{
    public enum GrowthStage { Seed, Sprouting, Mature}
    [SerializeField] private CropData cropData;
    private int currentGrowthAge = 0;
    private GameObject currentModel;
    private FarmPlot plot;
    private void OnEnable()
    {
        GameEvents.newDayStart += Grow;
    }

    private void OnDisable()
    {
        GameEvents.newDayStart -= Grow;
    }

    private void Start()
    {

    }

    public void Initialize(CropData data, int currentAge, FarmPlot farmPlot)
    {
        cropData = data;
        currentGrowthAge = currentAge;
        plot = farmPlot;
        UpdateVisuals();
    }
    public int GetCurrentGrowthAge => currentGrowthAge;

    private void Grow()
    {
        if (currentGrowthAge < cropData.GetDaysToGrow)
        {
            currentGrowthAge++;
            UpdateVisuals();
        }
    }

    private void UpdateVisuals()
    {
        if (currentModel != null)
        {
            Destroy(currentModel);
        }

        int stage = calculateStage();
        currentModel = Instantiate(cropData.GetStagePrefabs[stage], transform);
    }

    private int calculateStage()
    {
        if (currentGrowthAge == 0)
        {
            return 0;
        }

        if (currentGrowthAge >= cropData.GetDaysToGrow)
        {
            return 2;
        }

        return 1;
    }

    public bool Harvest()
    {
        if (currentGrowthAge >= cropData.GetDaysToGrow)
        {
            Debug.Log($"Harvested {cropData.GetCropName}");

            InventoryManager.Instance.AddItem(cropData.GetItemToHarvest, cropData.GetYieldAmount);

            if (plot != null)
            {
                plot.NotifyCropHarvest();
            }

            Destroy(gameObject);

            return true;
        }
        return false;
    }
}
