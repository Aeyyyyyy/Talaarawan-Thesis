using UnityEngine;
using TMPro;

public class QuestDetailPageUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questTitleText;
    [SerializeField] private TextMeshProUGUI questDescriptionText;

    public void RefreshPage()
    {
        Quest activeQuest = QuestManager.Instance.ActiveQuest;
        if (activeQuest != null)
        {
            questTitleText.text = activeQuest.GetQuestTitle;
            questDescriptionText.text = activeQuest.GetQuestDescription;
        }
        if (activeQuest == null)
        {
            questTitleText.text = "No Active Quest";
            questDescriptionText.text = "Try talking to the villagers to see the get an errand.";
        }
    }
}
