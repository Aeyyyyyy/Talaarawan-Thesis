using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField]private Dialouge dialogue;

    public void TriggerDialogue()
    {
        if (DialogueManager.Instance.isDialogueActive)
        {
            return;
        }
        if (dialogue != null)
        {
            DialogueManager.Instance.startDialogue(dialogue);
        }
        else
        {
            Debug.LogWarning("DialogueTrigger: No dialogue assigned to trigger.");
        }
    }
}
