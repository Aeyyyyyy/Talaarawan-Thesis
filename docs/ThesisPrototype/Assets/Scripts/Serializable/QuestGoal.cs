using UnityEngine;
using System.Collections.Generic;

public enum GoalType
{
    Talk,
    Gather,
    Craft,
    Trade,
    Plant,
    Harvest,
    InInventory,
    Build,
    Kill,
    Submit,
    Guide
}
[System.Serializable]
public class QuestGoal
{
    public GoalType goalType;
    public string targetID;
    public int requiredAmount;
    public int currentAmount;
    public string questClue;
    public string pathingClueID;
    public bool findNearestInScene = false;

    [HideInInspector] public List<string> uniqueTargetsMet = new List<string>();
    public bool isReached() => currentAmount >= requiredAmount;

    public void IncrementUnique(string id)
    {
        if (!uniqueTargetsMet.Contains(id))
        {
            uniqueTargetsMet.Add(id);
            currentAmount++;
        }
    }

    public string GetFormattedProgressText()
    {
        if (!string.IsNullOrEmpty(questClue))
        {
                return $"{questClue}: ({currentAmount}/{requiredAmount})";
        }

        return $"{goalType} {targetID}: {currentAmount}/{requiredAmount}";
    }
}
