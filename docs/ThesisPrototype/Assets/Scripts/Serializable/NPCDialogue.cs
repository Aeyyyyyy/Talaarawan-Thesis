using UnityEngine;

[System.Serializable]
public class NPCDialogue
{
    [SerializeField] private DialogueLine[] dialogueLines;

    public DialogueLine[] GetDialogueLines => dialogueLines;

    public NPCDialogue(DialogueLine[] dialogues)
    {
        dialogueLines = dialogues;
    }
}
