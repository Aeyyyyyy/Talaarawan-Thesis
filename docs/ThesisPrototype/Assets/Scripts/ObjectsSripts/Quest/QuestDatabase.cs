using UnityEngine;
using System.Collections.Generic;

public class QuestDatabase : MonoBehaviour
{
    public static QuestDatabase Instance;

    [SerializeField] private List<Quest> allQuests;

    private Dictionary<string, Quest> questLookup = new Dictionary<string, Quest>();

    private void Awake()
    {
        Instance = this;
        foreach (var q in allQuests)
        {
            q.ResetQuest();

            if (!questLookup.ContainsKey(q.GetQuestID))
            {
                questLookup.Add(q.GetQuestID, q);
            }
            else
            {
                Debug.LogError($"Duplicate Quest ID found: {q.GetQuestID} on {q.name}");
            }
        }
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[QuestDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }

    private void OnEnable()
    {
        GameEvents.OnGameInitialized += RegisterSystemReady;
    }

    private void OnDisable()
    {
        GameEvents.OnGameInitialized -= RegisterSystemReady;
    }

    public Quest GetQuestByID(string id)
    {
        if (questLookup.TryGetValue(id, out var quest))
        {
            return quest;
        }
        Debug.LogWarning($"Quest with ID {id} not found in database.");
        return null;
    }

    private void RegisterSystemReady()
    {
        if (GameInitializer.Instance != null)
        {
            GameInitializer.Instance.RegisterSystemReady();
        }
        else
        {
            Debug.LogWarning("[QuestDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }
}
