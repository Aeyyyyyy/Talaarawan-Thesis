using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SaveGameState : MonoBehaviour
{
    public static bool IsLoadingGame { get; private set; } = false;
    private void OnEnable()
    {
        GameEvents.OnGameSave += HandleSaveEvent;
        GameEvents.OnGameLoad += HandleLoadEvent;
    }

    private void OnDisable()
    {
        GameEvents.OnGameSave -= HandleSaveEvent;
        GameEvents.OnGameLoad -= HandleLoadEvent;
    }
    public void SaveGame(InputAction.CallbackContext context)
    {
        if (context.performed) 
        {
            GameEvents.TriggerGameSave();
        }
    }

    private void HandleSaveEvent()
    {
        SaveData dataToSave = new SaveData();

        dataToSave.saveName = GameSessionData.name;
        dataToSave.gender = GameSessionData.gender;
        dataToSave.currentGamePhase = GameSessionData.currentGamePhase;

        if (TryGetComponent(out PlayerAttribute playerAttribute))
        {
            dataToSave.currentPlayerHealth = playerAttribute.health.CurrentValue;
            dataToSave.currentPlayerHunger = playerAttribute.hunger.CurrentValue;

            dataToSave.respawnID = playerAttribute.GetCurrentRespawnID();
        }

        Vector3 playerPosition = transform.position;
        dataToSave.pX = playerPosition.x;
        dataToSave.pY = playerPosition.y;
        dataToSave.pZ = playerPosition.z;

        dataToSave.timeOfDay = TimeManager.Instance.currentTime;
        dataToSave.dayCount = TimeManager.Instance.dayCount;

        dataToSave.inventoryData = InventoryManager.Instance.GetSaveData();
        dataToSave.placeBuildings = BuildingManager.Instance.GetActiveBuildingSaveData();
        dataToSave.questData = QuestManager.Instance.GetSaveData();

        dataToSave.discoveredRecordIDs.Clear();
        dataToSave.discoveredRecordIDs = RecordManager.Instance.GetSaveData();

        dataToSave.isDogUnlocked = DogManager.Instance != null && DogManager.Instance.GetSaveData();

        dataToSave.foragableAreas.Clear();
        ForagableSpawn[] spawners = Object.FindObjectsByType<ForagableSpawn>(FindObjectsSortMode.None);
        foreach (ForagableSpawn spawner in spawners)
        {
            dataToSave.foragableAreas.Add(spawner.GetSaveData());
        }

        dataToSave.boarAreas.Clear();
        BoarSpawn[] boarSpawns = Object.FindObjectsByType<BoarSpawn>(FindObjectsSortMode.None);
        foreach (BoarSpawn boarSpawn in boarSpawns)
        {
            BoarArea boarArea = new BoarArea
            {
                spawnId = boarSpawn.GetSpawnerID,
                boarCount = boarSpawn.GetCurrentBoarCount
            };
            dataToSave.boarAreas.Add(boarArea);
        }

        dataToSave.squirrelAreas.Clear();
        SquirrelSpawners[] squirrelSpawns = Object.FindObjectsByType<SquirrelSpawners>(FindObjectsSortMode.None);
        foreach (SquirrelSpawners squirrelSpawn in squirrelSpawns)
        {
            SquirrelArea squirrelArea = new SquirrelArea
            {
                spawnID = squirrelSpawn.GetSpawnerID,
                squirrelCount = squirrelSpawn.GetCurrentSquirrelCount
            };
            dataToSave.squirrelAreas.Add(squirrelArea);
        }

        dataToSave.fishAreas.Clear();
        FishSpawn[] fishSpawns = Object.FindObjectsByType<FishSpawn>(FindObjectsSortMode.None);
        foreach (FishSpawn fishSpawn in fishSpawns)
        {
            dataToSave.fishAreas.Add(fishSpawn.GetSaveData());
        }

        dataToSave.farmPlots.Clear();
        FarmPlot[] farmPlots = Object.FindObjectsByType<FarmPlot>(FindObjectsSortMode.None);
        foreach (FarmPlot plot in farmPlots)
        {
            dataToSave.farmPlots.Add(plot.GetSaveData());
        }

        dataToSave.treeSpawners.Clear();
        TreeSpawner[] treeSpawners = Object.FindObjectsByType<TreeSpawner>(FindObjectsSortMode.None);
        foreach (TreeSpawner treeSpawner in treeSpawners)
        {
            dataToSave.treeSpawners.Add(treeSpawner.GetSaveData());
        }

        dataToSave.treeSapDataList.Clear();
        HarvestableTreeSaps[] sapTrees = Object.FindObjectsByType<HarvestableTreeSaps>(FindObjectsSortMode.None);
        foreach (HarvestableTreeSaps sapTree in sapTrees)
        {
            if (!string.IsNullOrEmpty(sapTree.treeId))
            {
                dataToSave.treeSapDataList.Add(sapTree.GetSaveData());
            }
        }

        dataToSave.honeyDataList.Clear();
        HarvestableHoney[] honeyTrees = Object.FindObjectsByType<HarvestableHoney>(FindObjectsSortMode.None);
        foreach (HarvestableHoney honeyTree in honeyTrees)
        {
            if (!string.IsNullOrEmpty(honeyTree.honeyId))
            {
                dataToSave.honeyDataList.Add(honeyTree.GetSaveData());
            }
        }

        dataToSave.npcDataList.Clear();
        NPCAgent[] agents = Object.FindObjectsByType<NPCAgent>(FindObjectsSortMode.None);
        foreach (NPCAgent agent in agents)
        {
            NPCDataSaveState npcData = agent.GetSaveData();
            if (npcData != null)
            {
                dataToSave.npcDataList.Add(npcData);
            }
        }

        SaveSystem.SaveGame(dataToSave, GameSessionData.currentSaveSlot);
        Debug.Log("Data saved");
    }
    
    private void HandleLoadEvent()
    {
        int activeSlot = GameSessionData.currentSaveSlot;
        bool fileExists = SaveSystem.SlotExists(activeSlot);

        SaveData loadedData = SaveSystem.LoadGame(activeSlot);
        IsLoadingGame = true;

        if (loadedData == null)
        {
            IsLoadingGame = false;
            Debug.LogWarning("[SaveGameState] Load failed: Save data is null.");
            return;
        }

        TimeManager.Instance.currentTime = loadedData.timeOfDay;
        TimeManager.Instance.dayCount = loadedData.dayCount;
        TimeManager.Instance.CheckAndTriggerHourChange(true);

        if (TryGetComponent(out PlayerAttribute attribute))
        {
            attribute.health.CurrentValue = loadedData.currentPlayerHealth;
            attribute.hunger.CurrentValue = loadedData.currentPlayerHunger;

            if (!string.IsNullOrEmpty(loadedData.respawnID))
            {
                attribute.SetRespawnID(loadedData.respawnID);
            }

            attribute.RefreshUI();
        }

        if (TryGetComponent(out CharacterController cc))
        {
            cc.enabled = false;
            transform.position = new Vector3(loadedData.pX, loadedData.pY, loadedData.pZ);
            cc.enabled = true;
        }

        GameSessionData.currentGamePhase = loadedData.currentGamePhase;
        GameEvents.TriggerGamePhaseChanged(GameSessionData.currentGamePhase);

        if (loadedData.foragableAreas != null)
        {
            Dictionary<string, ForagableSpawn> spawnerDict = new Dictionary<string, ForagableSpawn>();
            foreach (var spawner in Object.FindObjectsByType<ForagableSpawn>(FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(spawner.spawnerID))
                    spawnerDict[spawner.spawnerID] = spawner;
            }

            foreach (var areaData in loadedData.foragableAreas)
            {
                if (spawnerDict.TryGetValue(areaData.spawnerID, out var spawner))
                {
                    spawner.LoadData(areaData);
                }
            }
        }

        GameObject[] existingBoars = GameObject.FindGameObjectsWithTag("Boar");
        foreach (GameObject boar in existingBoars)
        {
            Destroy(boar);
        }

        if (loadedData.boarAreas != null)
        {
            Dictionary<string, BoarSpawn> boarDict = new Dictionary<string, BoarSpawn>();
            foreach (var boarSpawn in Object.FindObjectsByType<BoarSpawn>(FindObjectsSortMode.None))
            {
                boarDict[boarSpawn.GetSpawnerID] = boarSpawn;
            }

            foreach (var boarAreaData in loadedData.boarAreas)
            {
                if (boarDict.TryGetValue(boarAreaData.spawnId, out var boarSpawn))
                {
                    boarSpawn.LoadPool(boarAreaData.boarCount);
                }
            }
        }

        GameObject[] existingSquirrels = GameObject.FindGameObjectsWithTag("Squirrel");
        foreach (GameObject squirrel in existingSquirrels)
        {
            Destroy(squirrel);
        }

        if (loadedData.squirrelAreas != null)
        {
            Dictionary<string, SquirrelSpawners> squirrelDict = new Dictionary<string, SquirrelSpawners>();
            foreach (var squirrelSpawn in Object.FindObjectsByType<SquirrelSpawners>(FindObjectsSortMode.None))
            {
                squirrelDict[squirrelSpawn.GetSpawnerID] = squirrelSpawn;
            }

            foreach (var squirrelAreaData in loadedData.squirrelAreas)
            {
                if (squirrelDict.TryGetValue(squirrelAreaData.spawnID, out var squirrelSpawn))
                {
                    squirrelSpawn.LoadPool(squirrelAreaData.squirrelCount);
                }
            }
        }



        if (loadedData.fishAreas != null)
        {
            Dictionary<string, FishSpawn> fishDict = new Dictionary<string, FishSpawn>();
            foreach (var fishSpawn in Object.FindObjectsByType<FishSpawn>(FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(fishSpawn.spawnID))
                    fishDict[fishSpawn.spawnID] = fishSpawn;
            }

            foreach (var fishAreaData in loadedData.fishAreas)
            {
                if (fishDict.TryGetValue(fishAreaData.spawnerID, out var fishSpawn))
                {
                    fishSpawn.LoadData(fishAreaData);
                }
            }
        }

        if (loadedData.farmPlots != null)
        {
            Dictionary<string, FarmPlot> farmDict = new Dictionary<string, FarmPlot>();
            foreach (var plot in Object.FindObjectsByType<FarmPlot>(FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(plot.plotID))
                    farmDict[plot.plotID] = plot;
            }

            foreach (var plotData in loadedData.farmPlots)
            {
                if (farmDict.TryGetValue(plotData.plotID, out var plot))
                {
                    plot.LoadFromSaveData(plotData);
                }
            }
        }

        if (loadedData.treeSpawners != null)
        {
            Dictionary<string, TreeSpawner> treeDict = new Dictionary<string, TreeSpawner>();
            foreach (var treeSpawner in Object.FindObjectsByType<TreeSpawner>(FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(treeSpawner.spawnerID))
                    treeDict[treeSpawner.spawnerID] = treeSpawner;
            }

            foreach (var treeAreaData in loadedData.treeSpawners)
            {
                if (treeDict.TryGetValue(treeAreaData.spawnerID, out var treeSpawner))
                {
                    treeSpawner.LoadData(treeAreaData);
                }
            }
        }

        if (loadedData.treeSapDataList != null)
        {
            Dictionary<string, HarvestableTreeSaps> sapDict = new Dictionary<string, HarvestableTreeSaps>();
            foreach (var sapTree in Object.FindObjectsByType<HarvestableTreeSaps>(FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(sapTree.treeId))
                    sapDict[sapTree.treeId] = sapTree;
            }

            foreach (var sapData in loadedData.treeSapDataList)
            {
                if (sapDict.TryGetValue(sapData.treeId, out var sapTree))
                {
                    sapTree.LoadFromSaveData(sapData);
                }
            }
        }

        if (loadedData.honeyDataList != null)
        {
            Dictionary<string, HarvestableHoney> honeyDict = new Dictionary<string, HarvestableHoney>();
            foreach (var honey in Object.FindObjectsByType<HarvestableHoney>(FindObjectsSortMode.None))
            {
                if (!string.IsNullOrEmpty(honey.honeyId))
                    honeyDict[honey.honeyId] = honey;
            }

            foreach (var honeyData in loadedData.honeyDataList)
            {
                if (honeyDict.TryGetValue(honeyData.honeyId, out var honey))
                {
                    honey.LoadFromSaveData(honeyData);
                }
            }
        }

        if (!string.IsNullOrEmpty(loadedData.saveName))
        {
            GameSessionData.name = loadedData.saveName;
        }

        if (!string.IsNullOrEmpty(loadedData.gender))
        {
            GameSessionData.gender = loadedData.gender;
        }

        InventoryManager.Instance.LoadFromSaveData(loadedData.inventoryData);

        BuildingManager.Instance.LoadBuildings(loadedData.placeBuildings);

        QuestManager.Instance.LoadSaveData(loadedData.questData);

        if (loadedData.discoveredRecordIDs != null)
        {
            RecordManager.Instance.LoadFromSaveData(loadedData.discoveredRecordIDs);
        }

        if (DogManager.Instance != null)
        {
            DogManager.Instance.LoadFromSaveData(loadedData.isDogUnlocked);
        }

        if (loadedData.npcDataList != null)
        {
            Dictionary<string, NPCAgent> agentDict = new Dictionary<string, NPCAgent>();
            foreach (var agent in Object.FindObjectsByType<NPCAgent>(FindObjectsSortMode.None))
            {
                NPCIdentity identity = agent.GetComponent<NPCIdentity>();
                if (identity != null && identity.npcIdentity != null && !string.IsNullOrEmpty(identity.npcIdentity.GetNpcID))
                {
                    agentDict[identity.npcIdentity.GetNpcID] = agent;
                }
            }

            foreach (var npcData in loadedData.npcDataList)
            {
                if (agentDict.TryGetValue(npcData.npcID, out var agent))
                {
                    agent.LoadFromSaveData(npcData);
                }
            }
        }

        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[LoadGameState] Initialized, but no GameInitializer found in this scene.");
        }

        IsLoadingGame = false;
        Debug.Log("Data loaded");
    }
}