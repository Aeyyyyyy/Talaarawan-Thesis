using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestHUD : MonoBehaviour
{
    [SerializeField]private GameObject questHUD;
    [SerializeField]private Transform goalsPanel;
    [SerializeField]private GameObject goalsPrefab;
    [SerializeField]private TextMeshProUGUI questTitle;
    [SerializeField]private TextMeshProUGUI questFinishedText;

    private List<GameObject> goalObjects = new List<GameObject>();

    private bool isReady = false;

    private void Start()
    {
        isReady = true;
        UpdateQuestDisplay();
    }
    private void HideHUD(bool status)
    {
        if (!isReady)
        {
            return;
        }

        if (!status)
        {
            questHUD.SetActive(true);
            UpdateQuestDisplay();
        }
        else if (status)
        {
            questHUD.SetActive(false);
        }
    }

    private void OnEnable()
    {
        GameEvents.OnQuestUpdated += UpdateQuestDisplay;
        GameEvents.OnQuestAccepted += HandleQuestAccept;
        GameEvents.OnQuestTurnedIn += HandleQuestTurnedIn;
        GameEvents.OnQuestCompleted += HandleQuestCompleted;
        GameEvents.UITurnUpdated += HideHUD;
    }
    private void OnDisable()
    {
        GameEvents.OnQuestUpdated -= UpdateQuestDisplay;
        GameEvents.OnQuestAccepted -= HandleQuestAccept;
        GameEvents.OnQuestTurnedIn -= HandleQuestTurnedIn;
        GameEvents.OnQuestCompleted -= HandleQuestCompleted;
        GameEvents.UITurnUpdated -= HideHUD;
    }

    private void HandleQuestAccept(string questID)
    {
        UpdateQuestDisplay();
    }
    private void HandleQuestTurnedIn(string questID)
    {
        UpdateQuestDisplay();
    }
    private void HandleQuestCompleted(string questID)
    {
        UpdateQuestDisplay();
    }
    public void UpdateQuestDisplay()
    {
        foreach (GameObject obj in goalObjects)
        {
            Destroy(obj);
        }
        goalObjects.Clear();

        if (questFinishedText != null)
        {
            questFinishedText.gameObject.SetActive(false);
        }

        if (QuestManager.Instance.GetActiveQuest() == null)
        {
            questTitle.text = "No Active Quest";
            return;
        }

        QuestGoal[] goals = QuestManager.Instance.GetQuestProgressData();

        if (goals.Length == 0 || QuestManager.Instance.ActiveQuest == null)
        {
            questTitle.text = "No Active Quest";
            return;
        }

        questTitle.text = $"{QuestManager.Instance.ActiveQuest.GetQuestTitle}:";

        if (QuestManager.Instance.ActiveQuest != null && QuestManager.Instance.ActiveQuest.IsAllGoalsReached())
        {
            if (questFinishedText != null)
            {
                questFinishedText.gameObject.SetActive(true);
                questFinishedText.text = QuestManager.Instance.ActiveQuest.GetTurnInClue;
            }
            return;
        }

        int goalAdded = 0;

        foreach (QuestGoal goal in goals)
        {
            if (goalAdded == 5)
            {
                break;
            }
            GameObject newGoalObject = Instantiate(goalsPrefab, goalsPanel);
            goalObjects.Add(newGoalObject);

            if (newGoalObject.TryGetComponent(out QuestGoalComponent goalComponent))
            {
                string description = goal.GetFormattedProgressText();
                goalComponent.SetGoalDescription(description);
                goalAdded += 1;
            }

        }
    }
}
