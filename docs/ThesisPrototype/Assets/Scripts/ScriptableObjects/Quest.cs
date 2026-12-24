using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "Quest", menuName = "Scriptable Objects/Quest")]
public class Quest : ScriptableObject
{
    [SerializeField] private string questID;
    [SerializeField] private string questTitle;
    [SerializeField][TextArea] private string questDescription;
    [SerializeField] private List<QuestGoal> goals = new List<QuestGoal>();
    [SerializeField] private string turnInTargetID;
    [SerializeField] private string turnInClue;

    public string GetQuestID => questID;
    public string GetQuestTitle => questTitle;
    public string GetQuestDescription => questDescription;
    public List<QuestGoal> GetGoals => goals;
    public string GetTurnInTargetID => turnInTargetID;
    public string GetTurnInClue => turnInClue;

    public bool IsAllGoalsReached()
    {
        return goals.All(g => g.isReached());
    }

    public void ResetQuest()
    {
        foreach (var goal in goals)
        {
            goal.currentAmount = 0;
            goal.uniqueTargetsMet.Clear();
        }
    }

    public List<QuestGoal> GetQuestGoalsInOrder()
    {
        List<QuestGoal> orderedGoals = new List<QuestGoal>();

        foreach (var goal in goals)
        {
            if (!goal.isReached())
            {
                orderedGoals.Add(goal);
            }
        }

        foreach (var goal in goals)
        {
            if (goal.isReached())
            {
                orderedGoals.Add(goal);
            }
        }

        return orderedGoals;
    }
}
