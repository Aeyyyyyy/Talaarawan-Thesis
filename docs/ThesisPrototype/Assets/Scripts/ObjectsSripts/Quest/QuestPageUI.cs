using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuestPageUI : MonoBehaviour
{
    [SerializeField] private Transform listContainers;
    [SerializeField] private GameObject questPrefab;
    [SerializeField] private Sprite blankicon;
    [SerializeField] private Sprite exclamationIcon;
    [SerializeField] private Sprite checkMarkIcon;
    [SerializeField] private int QuestLimit = 9;

    public void RefreshQuestPage()
    {
        foreach (Transform child in listContainers)
        {
            Destroy(child.gameObject);
        }

        int totalDisplayedQuests = 0;

        Quest active = QuestManager.Instance.ActiveQuest;
        List<Quest> completed = QuestManager.Instance.GetCompletedQuests();

        if (active != null && totalDisplayedQuests < QuestLimit)
        {
            GameObject questPrefabs = Instantiate(questPrefab, listContainers);
            Sprite icon = active.IsAllGoalsReached() ? exclamationIcon : blankicon;
            questPrefabs.GetComponent<QuestSlot>().Setup(active.GetQuestTitle, icon);

            totalDisplayedQuests++;
        }

        foreach (Quest q in completed)
        {
            if (q == active)
            {
                continue;
            }
            if (totalDisplayedQuests >= QuestLimit)
            {
                break;
            }
            GameObject goalPrefabs = Instantiate(questPrefab, listContainers);
            goalPrefabs.GetComponent<QuestSlot>().Setup(q.GetQuestTitle, checkMarkIcon);
            totalDisplayedQuests++;
        }
    }
}
