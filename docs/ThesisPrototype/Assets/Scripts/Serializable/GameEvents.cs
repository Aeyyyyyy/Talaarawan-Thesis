using System;
using UnityEngine;

public static class GameEvents
{
    public static event System.Action<GoalType, string, int> OnQuestAction;
    public static event Action newDayStart;
    public static event System.Action<string> OnQuestAccepted;
    public static event System.Action<string> OnQuestActive;
    public static event System.Action<string> OnQuestCompleted;
    public static event System.Action<string> OnQuestTurnedIn;
    public static event System.Action<string, string> OnTalkQuestUpdated;
    public static event Action OnQuestUpdated;
    public static event Action OnGameSave;
    public static event Action OnGameLoad;
    public static event System.Action<string> BoarKilled;
    public static event System.Action<string> SquirrelKilled;
    public static event System.Action<bool> UITurnUpdated;
    public static event Action OnPlayerPassout;
    public static event System.Action<float, Vector3> OnPlayerDamage;
    public static event Action OnPlayerStarve;
    public static event System.Action<float> OnHourChange;
    public static event System.Action<int> OnGamePhaseChanged;
    public static event System.Action NewSpawnActivated;
    public static event System.Action OnGameInitialized;

    public static void TriggerNewDayStart()
    {
        newDayStart?.Invoke();
    }
    public static void TriggerQuestAction(GoalType type, string id, int amount = 1)
    {
        OnQuestAction?.Invoke(type, id, amount);
    }
    public static void TriggerQuestAccepted(string questId)
    {
        OnQuestAccepted?.Invoke(questId);
    }
    public static void TriggerQuestActive(string questId)
    {
        OnQuestActive?.Invoke(questId);
    }
    public static void TriggerQuestCompleted(string questId)
    {
        OnQuestCompleted?.Invoke(questId);
    }
    public static void TriggerQuestTurnedIn(string questId)
    {
        OnQuestTurnedIn?.Invoke(questId);
    }
    public static void TriggerTalkQuestUpdated(string questId, string npcID)
    {
        OnTalkQuestUpdated?.Invoke(questId, npcID);
    }
    public static void TriggerQuestUpdated()
    {
        OnQuestUpdated?.Invoke();
    }
    public static void TriggerGameSave()
    {
        OnGameSave?.Invoke();
    }
    public static void TriggerGameLoad()
    {
        OnGameLoad?.Invoke();
    }
    public static void TriggerBoarKilled(string spawnerID)
    {
        BoarKilled?.Invoke(spawnerID);
    }

    public static void TriggerSquirrelKilled(string spawnerID)
    {
        SquirrelKilled?.Invoke(spawnerID);
    }
    public static void TriggerUITurnOff(bool isTurnedOn)
    {
        UITurnUpdated?.Invoke(isTurnedOn);
    }
    public static void TriggerPlayerPassout()
    {
        OnPlayerPassout?.Invoke();
    }
    public static void TriggerPlayerDamage(float damageAmount, Vector3 damageSource)
    {
        OnPlayerDamage?.Invoke(damageAmount, damageSource);
    }

    public static void TriggerPlayerStarve()
    {
        OnPlayerStarve?.Invoke();
    }
    public static void TriggerHourChange(float hour)
    {
        OnHourChange?.Invoke(hour);
    }
    public static void TriggerGamePhaseChanged(int newPhase)
    {
        OnGamePhaseChanged?.Invoke(newPhase);
    }

    public static void TriggerNewSpawnActivated()
    {
        NewSpawnActivated?.Invoke();
    }
    public static void TriggerGameInitialized()
    {
        OnGameInitialized?.Invoke();
    }
}
