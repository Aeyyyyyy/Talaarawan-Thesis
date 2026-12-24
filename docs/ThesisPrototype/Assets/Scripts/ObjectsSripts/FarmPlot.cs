using UnityEngine;

public class FarmPlot : MonoBehaviour
{
    [SerializeField] private GameObject cropPrefab;
    private Crop currentCrop;
    private bool hasPlant = false;
    public string plotID;
    private string currentSeedID;
    public bool Plant(string seedItemId)
    {
        if (hasPlant)
        {
            return false;
        }

        CropData cropData = ItemDatabase.Instance.GetCropData(seedItemId);

        if (cropData)
        {
            currentSeedID = seedItemId;

            GameObject plantObj = Instantiate(cropPrefab, transform.position, Quaternion.identity, transform);
            currentCrop = plantObj.GetComponent<Crop>();
            currentCrop.Initialize(cropData, 0, this);

            hasPlant = true;
            return true;
        }
        return false;
    }

    public FarmPlotSave GetSaveData()
    {
        FarmPlotSave data = new FarmPlotSave();
        data.plotID = this.plotID;
        data.hasPlant = this.hasPlant;

        if (hasPlant && currentCrop != null)
        {
            data.seedID = this.currentSeedID;
            data.curretAge = currentCrop.GetCurrentGrowthAge;
        }
        return data;
    }

    public void LoadFromSaveData(FarmPlotSave data)
    {
        if (currentCrop != null)
        {
            Destroy(currentCrop.gameObject);
        }

        hasPlant = data.hasPlant;
        currentSeedID = data.seedID;

        if (hasPlant)
        {
            CropData cropData = ItemDatabase.Instance.GetCropData(currentSeedID);
            if (cropData != null)
            {
                GameObject plantObj = Instantiate(cropPrefab, transform.position, Quaternion.identity, transform);
                currentCrop = plantObj.GetComponent<Crop>();
                currentCrop.Initialize(cropData, data.curretAge, this);
            }
        }
    }

    public void NotifyCropHarvest()
    {
        hasPlant = false;
        currentCrop = null;
    }
}
