using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Dialouge", menuName = "Scriptable Objects/Dialouge")]
public class Dialouge : ScriptableObject
{
    [SerializeField] private DialogueLine[] dialogueLines;
    [SerializeField] private bool hasChoices;
    [SerializeField] private DialogueChoices[] choices;

    public DialogueLine[] GetDialogueLines => dialogueLines;
    public bool GetHasChoices => hasChoices;
    public DialogueChoices[] GetChoices => choices;
}
