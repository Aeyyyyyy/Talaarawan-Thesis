using UnityEngine;

[System.Serializable]
public class DialogueChoices
{
    [TextArea(2, 5)]
    public string choiceText;
    public enum ChoiceEffect
    {
        None,
        QuestAccept,
        QuestTurnIn,
        Trade,
        Craft,
        Teleport,
        Submit,
        EndGame
    }

    public ChoiceEffect choiceEffect;
    public string targetID;
    public Dialouge nextDialogue;
}
