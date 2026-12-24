using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ChoicesSlot : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI choiceText;
    [SerializeField] private Button choiceButton;
    private string targetID;
    private Dialouge nextNode;
    private DialogueChoices.ChoiceEffect effect;
    public void SetupChoice(DialogueChoices choice)
    {
        choiceText.text = choice.choiceText;
        targetID = choice.targetID;
        effect=choice.choiceEffect;
        nextNode = choice.nextDialogue;
    }
    public void onClick()
    {
        Debug.Log("Choice clicked: " + effect);
        handleChoiceEffect();
        DialogueChoicesManager.Instance.closeChoices();

        if (nextNode != null)
        {
            DialogueManager.Instance.startDialogue(nextNode);
        }
        else
        {
            DialogueManager.Instance.endDialogue();

            if (effect == DialogueChoices.ChoiceEffect.Craft)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
    private void handleChoiceEffect()
    {
        switch (effect)
        {
            case DialogueChoices.ChoiceEffect.None:
                // No effect, do nothing
                break;
            case DialogueChoices.ChoiceEffect.QuestAccept:
                QuestManager.Instance.AcceptQuest(targetID);
                break;
            case DialogueChoices.ChoiceEffect.QuestTurnIn:
                QuestManager.Instance.TurnInQuest();
                break;
            case DialogueChoices.ChoiceEffect.Trade:
                TradableUI.Instance.openTradeUI();
                break;
            case DialogueChoices.ChoiceEffect.Craft:
                Debug.Log("Crafting UI should open now.");
                CraftableUI.Instance.ToggleCraftableUI();
                break;
            case DialogueChoices.ChoiceEffect.Teleport:
                TeleportPlayerManager.Instance.TeleportPlayer(targetID);
                break;
            case DialogueChoices.ChoiceEffect.Submit:
                if (QuestManager.Instance.ActiveQuest != null)
                {
                    bool submitted = QuestManager.Instance.TrySubmitActiveQuestItems();

                    if (submitted)
                    {
                        Debug.Log("Items handed over to NPC successfully!");
                    }
                }
                break;
            case DialogueChoices.ChoiceEffect.EndGame:
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                SceneManager.LoadScene("Start", LoadSceneMode.Single);
                break;
        }
    }
}
