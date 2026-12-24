using TMPro;
using UnityEngine;

public class QuestGoalComponent : MonoBehaviour
{
    private string goalDescription;
    [SerializeField]private TextMeshProUGUI goalProgressDisplay;

    public void SetGoalDescription(string description)
    {
        goalDescription = description;

        if (goalProgressDisplay != null)
        {
            goalProgressDisplay.text = goalDescription;
        }
    }
}
