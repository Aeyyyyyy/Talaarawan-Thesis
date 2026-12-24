using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Current Status")]
    [SerializeField] private Quest activeQuest;
    private Quest previousQuest;

    [SerializeField] private List<Quest> completedQuest = new List<Quest>();

    public Quest ActiveQuest => activeQuest;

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

    private void Start()
    {
        
    }

    public void DebugCheck(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            DebugLogCurrentProgress();
        }
    }

    private void OnEnable()
    {
        GameEvents.OnQuestAction += ProcessAction;
    }

    private void OnDisable()
    {
        GameEvents.OnQuestAction -= ProcessAction;
    }

    public void AcceptQuest(string id)
    {
        if (activeQuest != null)
        {
            return;
        }

        if (completedQuest.Exists(q => q.GetQuestID == id))
        {
            return;
        }

        Quest newQuest = QuestDatabase.Instance.GetQuestByID(id);

        if (newQuest != null)
        {
            activeQuest = newQuest;
            activeQuest.ResetQuest();
            GameEvents.TriggerQuestAccepted(id);
            Debug.Log($"Quest '{activeQuest.GetQuestTitle}' accepted.");
        }
    }

    public void TurnInQuest()
    {
        if (activeQuest != null && activeQuest.IsAllGoalsReached())
        {
            GameEvents.TriggerQuestTurnedIn(activeQuest.GetQuestID);
            Debug.Log($"Quest Turned In: {activeQuest.GetQuestTitle}");

            if (!completedQuest.Contains(activeQuest))
            {
                completedQuest.Add(activeQuest);
            }

            previousQuest = activeQuest;
            activeQuest = null;
        }
    }

    private void ProcessAction(GoalType type, string targetId, int amount)
    {
        if (activeQuest == null || activeQuest.IsAllGoalsReached())
        {
            return;
        }

        bool progressMade = false;

        foreach (var goal in activeQuest.GetGoals)
        {
            if (goal.goalType == type)
            {
                if (type == GoalType.Talk && goal.targetID == "any_villager")
                {
                    goal.IncrementUnique(targetId);
                    goal.currentAmount = goal.uniqueTargetsMet.Count;
                    progressMade = true;
                }
                else if (goal.targetID == targetId && !goal.isReached())
                {
                    if (type == GoalType.Talk)
                    {
                        int oldAmount = goal.currentAmount;
                        goal.IncrementUnique(targetId);

                        if (goal.currentAmount > oldAmount)
                        {
                            progressMade = true;
                        }
                    }
                    else
                    {
                        goal.currentAmount += amount;
                        progressMade = true;
                    }
                }
            }
        }
        if (progressMade)
        {
            Debug.Log($"Quest Progress Updated!");

            string questID = activeQuest.GetQuestID;
            GameEvents.TriggerQuestUpdated();
            if (type == GoalType.Talk)
            {
                GameEvents.TriggerTalkQuestUpdated(questID, targetId);
            }

            if (activeQuest.IsAllGoalsReached())
            {
                GameEvents.TriggerQuestCompleted(questID);
                Debug.Log($"All goals reached for quest: {activeQuest.GetQuestTitle}");
            }
        }
    }

    public bool TrySubmitActiveQuestItems()
    {
        if (activeQuest == null || activeQuest.IsAllGoalsReached())
        {
            Debug.LogWarning("[QuestManager] No active quest to submit items for.");
            return false;
        }

        bool itemsSubmitted = false;

        foreach (var goal in activeQuest.GetGoals)
        {
            if (goal.goalType == GoalType.Submit && !goal.isReached())
            {
                string requiredItemID = goal.targetID;

                int neededAmount = goal.requiredAmount - goal.currentAmount;
                int playerHasAmount = InventoryManager.Instance.getItemAmount(requiredItemID);

                if (playerHasAmount <= 0)
                {
                    continue;
                }

                int amountToSubmit = Mathf.Min(neededAmount, playerHasAmount);

                if (amountToSubmit > 0)
                {
                    bool success = InventoryManager.Instance.RemoveItem(requiredItemID, amountToSubmit);
                    if (success)
                    {
                        GameEvents.TriggerQuestAction(GoalType.Submit, requiredItemID, amountToSubmit);

                        itemsSubmitted = true;
                        Debug.Log($"[QuestManager] Successfully submitted {amountToSubmit}x {requiredItemID}");
                    }
                }
            }
        }

        if (!itemsSubmitted)
        {
            Debug.LogWarning("[QuestManager] Could not submit any items (insufficient quantity or items missing).");
        }

        return itemsSubmitted;
    }

    public string GetActiveQuest()
    {
        return activeQuest != null ? activeQuest.GetQuestID : null;
    }
    public string GetPreviousQuest()
    {
        return previousQuest != null ? previousQuest.GetQuestID : null;
    }

    public bool IsTalkQuestReached(string npcID)
    {
        if (activeQuest == null)
        {
            return false;
        }

        foreach (var goal in activeQuest.GetGoals)
        {
            if (goal.goalType == GoalType.Talk && goal.targetID == npcID)
            {
                return goal.isReached();
            }
        }
        return false;
    }

    public List<Quest> GetCompletedQuests()
    {
        return completedQuest;
    }

    public QuestData GetSaveData()
    {
        QuestData data = new QuestData();

        if (activeQuest != null)
        {
            data.activeQuestID = activeQuest.GetQuestID;
            foreach (var goal in activeQuest.GetGoals)
            {
                data.goalProgress.Add(goal.currentAmount);
                data.goalUniqueTargets.Add(new StringListWrapper { list = new List<string>(goal.uniqueTargetsMet) });
            }
        }

        data.previousQuestID = previousQuest != null ? previousQuest.GetQuestID : null;

        foreach (var q in completedQuest)
        {
            data.completedQuestIDs.Add(q.GetQuestID);
        }

        return data;
    }

    public QuestGoal[] GetQuestProgressData()
    {
        if (activeQuest != null)
        {
            return activeQuest.GetQuestGoalsInOrder().ToArray();
        }

        return new QuestGoal[0];
    }

    public bool IsCurrentQuestCompleted()
    {
        return activeQuest != null && completedQuest.Exists(q => q.GetQuestID == activeQuest.GetQuestID);
    }

    public void LoadSaveData(QuestData data)
    {
        activeQuest = null;
        previousQuest = null;
        completedQuest.Clear();

        foreach (string id in data.completedQuestIDs)
        {
            Quest q = QuestDatabase.Instance.GetQuestByID(id);
            if (q != null) completedQuest.Add(q);
        }

        if (!string.IsNullOrEmpty(data.previousQuestID))
        {
            previousQuest = QuestDatabase.Instance.GetQuestByID(data.previousQuestID);
            GameEvents.TriggerQuestTurnedIn(previousQuest.GetQuestID);
        }

        if (!string.IsNullOrEmpty(data.activeQuestID))
        {
            Quest active = QuestDatabase.Instance.GetQuestByID(data.activeQuestID);
            if (active != null)
            {
                activeQuest = active;

                for (int i = 0; i < activeQuest.GetGoals.Count; i++)
                {
                    if (i < data.goalProgress.Count && i < data.goalUniqueTargets.Count)
                    {
                        activeQuest.GetGoals[i].currentAmount = data.goalProgress[i];
                        activeQuest.GetGoals[i].uniqueTargetsMet = new List<string>(data.goalUniqueTargets[i].list);
                    }
                }

                GameEvents.TriggerQuestAccepted(activeQuest.GetQuestID);

                if (activeQuest.IsAllGoalsReached())
                {
                    GameEvents.TriggerQuestCompleted(activeQuest.GetQuestID);
                }
            }
        }
    }

    public void DebugLogCurrentProgress()
    {
        QuestGoal[] progressData = GetQuestProgressData();

        if (progressData.Length == 0)
        {
            Debug.Log("[Quest Test]: No active quest right now.");
            return;
        }
        Debug.Log($"[Quest Test]: Current progress for quest '{activeQuest.GetQuestTitle}':");

        foreach (var goal in progressData)
        {
            Debug.Log(goal.GetFormattedProgressText());
        }
    }
}
