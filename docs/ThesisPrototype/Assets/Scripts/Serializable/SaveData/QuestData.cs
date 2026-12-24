using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class QuestData
{
    public string activeQuestID;
    public string previousQuestID;
    public List<int> goalProgress = new List<int>();
    public List<string> completedQuestIDs = new List<string>();
    public List<StringListWrapper> goalUniqueTargets = new List<StringListWrapper>();
}
