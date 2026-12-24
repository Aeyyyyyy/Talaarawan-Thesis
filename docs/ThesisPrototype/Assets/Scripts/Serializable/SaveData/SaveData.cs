using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public string saveName;
    public string gender;
    public int currentGamePhase = 1;
    public string respawnID;
    public bool isDogUnlocked = false;
    public float currentPlayerHealth = 100f;
    public float currentPlayerHunger = 100f;
    public float pX;
    public float pY;
    public float pZ;
    public float timeOfDay;
    public int dayCount;
    public InventorySaveData inventoryData;
    public QuestData questData;
    public List<string> discoveredRecordIDs = new List<string>();
    public List<BuildingSaveData> placeBuildings = new List<BuildingSaveData>();
    public List<ForagableAreaSaveData> foragableAreas = new List<ForagableAreaSaveData>();
    public List<TreeSpawnerSaveData> treeSpawners = new List<TreeSpawnerSaveData>();
    public List<BoarArea> boarAreas = new List<BoarArea>();
    public List<SquirrelArea> squirrelAreas = new List<SquirrelArea>();
    public List<FishArea> fishAreas = new List<FishArea>();
    public List<FarmPlotSave> farmPlots = new List<FarmPlotSave>();
    public List<SapTreeSaveData> treeSapDataList = new List<SapTreeSaveData>();
    public List<HoneySaveData> honeyDataList = new List<HoneySaveData>();
    public List<NPCDataSaveState> npcDataList = new List<NPCDataSaveState>();
}
