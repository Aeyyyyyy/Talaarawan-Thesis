using UnityEngine;

[RequireComponent(typeof(NPCIdentity))]
public class NPCInteractable : MonoBehaviour
{
    private NPCIdentity identity;
    private NPCAgent npcAgent;
    private void Awake()
    {
        identity = GetComponent<NPCIdentity>();
        npcAgent = GetComponent<NPCAgent>();
    }

    public void Interact()
    {
        if (DialogueManager.Instance.isDialogueActive)
        {
            return;
        }

        Dialouge dialougeToPlay = identity.activeDialogue != null ? identity.activeDialogue : identity.defaultDialogue;

        if (dialougeToPlay != null)
        {
            if (npcAgent != null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    npcAgent.FaceTarget(playerObj.transform);
                }
            }

            DialogueManager.Instance.startDialogue(dialougeToPlay, npcAgent);

            GameEvents.TriggerQuestAction(GoalType.Talk, identity.npcIdentity.GetNpcID, 1);
        }
        else
        {
            Debug.LogWarning($"No dialogue found for NPC {identity.npcIdentity.GetNpcID}");
        }
    }
}
