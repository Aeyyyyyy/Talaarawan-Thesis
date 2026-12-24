using System.Collections.Generic;
using UnityEngine;

public class TutorialDatabase : MonoBehaviour
{
    public static TutorialDatabase Instance { get; private set; }

    [SerializeField] private List<Tutorial> tutorialList = new List<Tutorial>();

    private Dictionary<string, Tutorial> tutorialDictionary;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitializeDatabase();
    }

    private void OnEnable()
    {
        GameEvents.OnGameInitialized += RegisterSystemReady;
    }

    private void OnDisable()
    {
        GameEvents.OnGameInitialized -= RegisterSystemReady;
    }

    private void InitializeDatabase()
    {
        tutorialDictionary = new Dictionary<string, Tutorial>();

        foreach (Tutorial tutorial in tutorialList)
        {
            if (tutorial == null) continue;

            string id = tutorial.GetTutorialID;

            if (string.IsNullOrEmpty(id))
            {
                Debug.LogWarning($"Tutorial with empty ID found in the database. Skipping this tutorial.");
                continue;
            }

            if (!tutorialDictionary.ContainsKey(id))
            {
                tutorialDictionary.Add(id, tutorial);
            }
            else
            {
                Debug.LogError($"Duplicate tutorial ID '{id}' found in the database. Each tutorial must have a unique ID.");
            }
        }
    }

    public Tutorial GetTutorial(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        if (tutorialDictionary.TryGetValue(id, out Tutorial tutorial))
        {
            return tutorial;
        }

        Debug.LogWarning($"Tutorial with ID '{id}' not found in the database.");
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
            Debug.LogWarning("[TutorialDatabase] Initialized, but no GameInitializer found in this scene.");
        }
    }
}
