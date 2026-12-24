using UnityEngine;

public static class SaveSlotManager
{
    public static SaveSlotHeader GetSlotHeader(int slotIndex)
    {
        SaveData data = SaveSystem.LoadGame(slotIndex);
        if (data == null)
        {
            return new SaveSlotHeader { exists = false };
        }

        return new SaveSlotHeader
        {
            saveName = data.saveName,
            dayCount = data.dayCount,
            gender = data.gender,
            exists = true
        };
    }
}
