using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("Refrences")]
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI npcName;
    [SerializeField] private Image npcImage;
    [SerializeField] private Image playerImage;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private GameObject blurPanel;
    [SerializeField] private Image itemToShowObject;
    [SerializeField] private GameObject namePanel;
    [SerializeField] private CanvasGroup dialogueCanvasGroup;

    [SerializeField] private float textSpeed = 0.05f;

    [SerializeField] private List<MainCharacterAvatar> mcAvatars = new List<MainCharacterAvatar>();

    private Queue<DialogueLine> sentences;
    private Dialouge currentData;
    private bool isTyping = false;
    private string currentSentence = "";
    private NPCAgent activeTalkingAgent;
    public bool isDialogueActive { get; private set; }
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        sentences = new Queue<DialogueLine>();
        dialogueUI.SetActive(false);
    }
    private void Update()
    {
        if (!isDialogueActive) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (DialogueChoicesManager.Instance != null && DialogueChoicesManager.Instance.gameObject.activeInHierarchy)
            {
                return;
            }

            displayNextDialogue();
        }
    }
    public void startDialogue(Dialouge data, NPCAgent talkingAgent = null)
    {
        isDialogueActive = true;
        currentData = data;
        dialogueUI.SetActive(true);
        GameEvents.TriggerUITurnOff(!dialogueUI);
        InventoryUI.Instance?.SelectorStateController(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        activeTalkingAgent = talkingAgent;
        if (activeTalkingAgent != null)
        {
            activeTalkingAgent.Pause();
        }

        sentences.Clear();

        foreach (var sentence in data.GetDialogueLines)
        {
            sentences.Enqueue(sentence);
        }

        displayNextDialogue();
    }

    public void displayNextDialogue()
    {
        if (!isDialogueActive)
        {
            return;
        }

        if (isTyping)
        {
            finishSentence();
            return;
        }

        if (DialogueChoicesManager.Instance != null && DialogueChoicesManager.Instance.gameObject.activeInHierarchy)
        {
            return;
        }

        if (sentences.Count == 0)
        {
            if (currentData.GetHasChoices)
            {
                DialogueChoicesManager.Instance.openChoices(currentData);
                return;
            }
            else
            {
                endDialogue();
                return;
            }
        }
        if (Cursor.visible == false && Cursor.lockState == CursorLockMode.Locked) 
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        DialogueLine line = sentences.Dequeue();

        currentSentence = line.sentence.Replace("{Playername}", GameSessionData.name);

        ResolveName(line.speakerName);
        updatePortrait(line.speakerImage, line.playerImage);
        updateBackground(line.backgroundOverride);
        updateItemToShow(line.itemToShow);
        StartCoroutine(typeSentence(currentSentence));

    }

    private void finishSentence()
    {
        StopAllCoroutines();
        isTyping = false;
        dialogueText.text = currentSentence;
    }

    private void updatePortrait(Sprite speaker, Sprite player)
    {
        if (speaker != null)
        {
            npcImage.gameObject.SetActive(true);
            npcImage.sprite = ResolvePortrait(speaker);
        }
        else
        {
            npcImage.gameObject.SetActive(false);
        }

        if (player != null)
        {
            playerImage.gameObject.SetActive(true);
            playerImage.sprite = ResolvePortrait(player);
        }
        else
        {
            playerImage.gameObject.SetActive(false);
        }
    }

    private void ResolveName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Equals("{narrator}", System.StringComparison.OrdinalIgnoreCase))
        {
            namePanel.SetActive(false);
            return;
        }

        namePanel.SetActive(true);

        if (name.Equals("Player", System.StringComparison.OrdinalIgnoreCase))
        {
            npcName.text = GameSessionData.name;
            return;
        }

        npcName.text = name;
    }

    private Sprite ResolvePortrait(Sprite inputSprite)
    {
        if (inputSprite == null)
        {
            return null;
        }

        foreach (var avatar in mcAvatars)
        {
            if (avatar.placeholderImage == inputSprite)
            {
                bool isMale = string.Equals(GameSessionData.gender, "Male", System.StringComparison.OrdinalIgnoreCase);

                Sprite resolvedSprite = isMale ? avatar.MaleEquivalent : avatar.FemaleEquivalent;
                return resolvedSprite != null ? resolvedSprite : inputSprite;
            }
        }

        return inputSprite;
    }
    private void updateBackground(Sprite backgroundToUse)
    {
        if (backgroundToUse != null)
        {
            backgroundImage.gameObject.SetActive(true);
            backgroundImage.sprite = backgroundToUse;

            blurPanel.gameObject.SetActive(false);
        }
        else
        {
            backgroundImage.gameObject.SetActive(false);
            blurPanel.gameObject.SetActive(true);
        }
    }
    private void updateItemToShow(Sprite itemToShow)
    {
        if (itemToShow != null)
        {
            itemToShowObject.gameObject.SetActive(true);
            itemToShowObject.sprite = itemToShow;
        }
        else
        {
            itemToShowObject.gameObject.SetActive(false);
        }
    }

    IEnumerator typeSentence(string sentenceToType)
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char letter in sentenceToType.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }
        isTyping = false;
    }

    public void endDialogue()
    {
        isDialogueActive = false;
        dialogueUI.SetActive(false);

        if (activeTalkingAgent != null)
        {
            activeTalkingAgent.Resume();
            activeTalkingAgent = null;
        }

        if (UIStateChecker.IsAnyUIActive())
        {
            return;
        }
        GameEvents.TriggerUITurnOff(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
    }
}
