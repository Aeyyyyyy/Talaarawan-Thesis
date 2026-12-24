using UnityEngine;

public class DialogueChoicesManager : MonoBehaviour
{

    public static DialogueChoicesManager Instance;

    [Header("References")]
    [SerializeField] private Transform dialogueChoicesPanel;
    [SerializeField] private GameObject dialogueParent;
    [SerializeField] private GameObject choicePrefab;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        dialogueParent.SetActive(false);
    }

    public void displayChoices(DialogueChoices[] currentChoices)
    {
        foreach (Transform child in dialogueChoicesPanel)
        {
            Destroy(child.gameObject);
        }

        foreach (DialogueChoices choice in currentChoices)
        {
            GameObject choiceSlot = Instantiate(choicePrefab, dialogueChoicesPanel);
            ChoicesSlot slot = choiceSlot.GetComponent<ChoicesSlot>();

            slot.SetupChoice(choice);
        }
    }

    public void openChoices(Dialouge data)
    {
        if (data.GetHasChoices && data.GetChoices != null && data.GetChoices.Length > 0)
        {
            dialogueParent.SetActive(true);
            displayChoices(data.GetChoices);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            closeChoices();
        }
    }

    public void closeChoices()
    {
        dialogueParent.SetActive(false);
    }
}
