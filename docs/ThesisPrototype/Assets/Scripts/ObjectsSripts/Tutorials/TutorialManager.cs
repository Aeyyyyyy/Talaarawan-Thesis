using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [SerializeField] private GameObject tutorialScreen;
    [SerializeField] private Image tutorialImageDisplay;
    [SerializeField] private TextMeshProUGUI tutorialText;

    private int currentTutorialIndex = 0;
    private int totalTutorials = 0;
    private bool isTutorialActive = false;

    private TutorialLine[] loadedLines;

    public bool IsTutorialActive => isTutorialActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (tutorialScreen == null) return;
        CloseTutorial();
    }

    public void StartTutorial(string tutorialId)
    {
        if (isTutorialActive) return;

        if (!InitializeTutorial(tutorialId))
        {
            Debug.LogError($"[TutorialManager] Failed to start tutorial with ID: {tutorialId}");
            return;
        }

        isTutorialActive = true;

        if (tutorialScreen != null)
        {
            tutorialScreen.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameEvents.TriggerUITurnOff(isTutorialActive);
        InventoryUI.Instance?.SelectorStateController(false);
        ShowTutorial(currentTutorialIndex);
    }

    private bool InitializeTutorial(string tutorialID)
    {
        if (TutorialDatabase.Instance == null)
        {
            Debug.LogError("[TutorialManager] TutorialDatabase instance is missing!");
            return false;
        }

        Tutorial tutorial = TutorialDatabase.Instance.GetTutorial(tutorialID);

        if (tutorial == null || tutorial.GetTutorialLines == null || tutorial.GetTutorialLines.Length == 0)
        {
            Debug.LogWarning($"[TutorialManager] No valid tutorial lines found for ID: '{tutorialID}'");
            return false;
        }

        currentTutorialIndex = 0;
        loadedLines = tutorial.GetTutorialLines;
        totalTutorials = loadedLines.Length;
        return true;
    }

    public void ShowTutorial(int index)
    {
        if (loadedLines == null || index < 0 || index >= loadedLines.Length) return;

        if (tutorialText != null)
        {
            tutorialText.text = loadedLines[index].tutorialLine;
        }

        if (tutorialImageDisplay != null)
        {
            tutorialImageDisplay.sprite = loadedLines[index].lineImage;
            tutorialImageDisplay.gameObject.SetActive(tutorialImageDisplay.sprite != null);
            tutorialImageDisplay.preserveAspect = true;
        }
    }

    public void CloseTutorial()
    {
        currentTutorialIndex = 0;
        totalTutorials = 0;
        loadedLines = null;

        if (tutorialScreen != null)
        {
            tutorialScreen.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        isTutorialActive = false;
        GameEvents.TriggerUITurnOff(isTutorialActive);
    }

    public void NextLine()
    {
        if (!isTutorialActive) return;

        if (currentTutorialIndex < totalTutorials - 1)
        {
            currentTutorialIndex++;
            ShowTutorial(currentTutorialIndex);
        }
    }

    public void PreviousLine()
    {
        if (!isTutorialActive) return;

        if (currentTutorialIndex > 0)
        {
            currentTutorialIndex--;
            ShowTutorial(currentTutorialIndex);
        }
    }
}
