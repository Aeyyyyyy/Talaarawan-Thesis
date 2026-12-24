using UnityEngine;

public class GamePhaseChanger : MonoBehaviour
{
    public void ChangeGamePhase(int newPhase)
    {
        if(GameSessionData.currentGamePhase == newPhase)
        {
            Debug.LogWarning($"[GamePhaseChanger] Already in Game Phase {newPhase}. Ignoring request.");
            return;
        }

        if(newPhase < 1)
        {
            Debug.LogError($"[GamePhaseChanger] Invalid Game Phase {newPhase}. Ignoring request.");
            return;
        }

        int previousPhase = GameSessionData.currentGamePhase;

        GameSessionData.currentGamePhase = newPhase;
        GameEvents.TriggerGamePhaseChanged(newPhase);
        Debug.Log($"[GamePhaseChanger] Transited from Phase {previousPhase} to Phase {newPhase}.");
    }
}