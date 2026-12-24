using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance;
    [SerializeField] private List<string> buildableItemId;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public List<BuildingSaveData> GetActiveBuildingSaveData()
    {
        List<BuildingSaveData>  saveDataList = new List<BuildingSaveData>();

        GameObject[] sceneBuildings = GameObject.FindGameObjectsWithTag("Building");

        foreach (GameObject obj in sceneBuildings)
        {
            string id = GetBuildingID(obj);

            if (string.IsNullOrEmpty(id))
            {
                continue;
            }

            BuildingSaveData saveData = new BuildingSaveData
            {
                buildingItemId = id,
                position = obj.transform.position,
                rotation = obj.transform.eulerAngles,
            };

            if (obj.TryGetComponent(out WaterTrap trap))
            {
                saveData.contentData = trap.GetTrapSaveData();
            }

            saveDataList.Add(saveData);
        }
        return saveDataList;
    }

    public void LoadBuildings(List<BuildingSaveData> saveData)
    {
        GameObject[] existing = GameObject.FindGameObjectsWithTag("Building");
        foreach (var b in existing)
        {
            Destroy(b);
        }

        foreach (var data in saveData)
        {
            Item itemResult = ItemDatabase.Instance.GetItem(data.buildingItemId);

            if (itemResult != null && itemResult.getItemType == Item.ItemType.Building)
            {
                BuildingData buildData = itemResult.getBuildingData;
                GameObject newBuild = Instantiate(buildData.GetStructurePrefab, data.position, Quaternion.Euler(data.rotation));

                if (newBuild.TryGetComponent(out WaterTrap trap))
                {
                    trap.LoadTrapData(data.contentData);
                }
            }
        }
    }

    private string GetBuildingID(GameObject building)
    {
        BuildingIdHolder idHolder = building.GetComponent<BuildingIdHolder>();

        if (idHolder != null)
        {
            return idHolder.GetBuildingID;
        }

        return null;
    }
}
