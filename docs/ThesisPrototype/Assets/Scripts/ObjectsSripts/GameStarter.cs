using System.Collections;
using UnityEngine;

public class GameStarter : MonoBehaviour
{
    [SerializeField] private Dialouge introDialogue;

    private IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();

        if (GameSessionData.isNewGame)
        {
            Debug.Log("Starting New Game: Triggering Intro Dialogue.");
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.startDialogue(introDialogue);
            }
        }
        else
        {
            Debug.Log("Loading Existing Game: Triggering Load Event.");
            GameEvents.TriggerGameLoad();
        }
    }
}
