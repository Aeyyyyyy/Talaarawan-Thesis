using UnityEngine;

public class NPCIdentity : MonoBehaviour
{
    public NPCData npcIdentity;

    [SerializeField] private GameObject nameTagPrefab;
    [SerializeField] private Transform uiCanvasTransform;
    [SerializeField] private Transform headTarget;

    [SerializeField] private NPCStageHelper[] acceptedQuest;
    [SerializeField] private NPCStageHelper[] activeQuest;
    [SerializeField] private NPCStageHelper[] talkQuestProgression;
    [SerializeField] private NPCStageHelper[] finishedQuest;
    [SerializeField] private NPCStageHelper[] turnedInQuest;
    public Dialouge activeDialogue;
    public Dialouge defaultDialogue;

    private void OnEnable()
    {
        GameEvents.OnQuestAccepted += LoadDialogueAcceptQuest;
        GameEvents.OnQuestActive += LoadDialogueCurrentQuest;
        GameEvents.OnQuestCompleted += LoadDialogueFinishedQuest;
        GameEvents.OnQuestTurnedIn += LoadDialogueTurnedInQuest;
        GameEvents.OnTalkQuestUpdated += LoadDialogueTalkQuestProgression;
        GameEvents.OnGameLoad += OnGameLoad;
    }

    private void OnDisable()
    {
        GameEvents.OnQuestAccepted -= LoadDialogueAcceptQuest;
        GameEvents.OnQuestActive -= LoadDialogueCurrentQuest;
        GameEvents.OnQuestCompleted -= LoadDialogueFinishedQuest;
        GameEvents.OnQuestTurnedIn -= LoadDialogueTurnedInQuest;
        GameEvents.OnTalkQuestUpdated -= LoadDialogueTalkQuestProgression;
        GameEvents.OnGameLoad -= OnGameLoad;
    }


    private void Start()
    {
        if (nameTagPrefab != null && uiCanvasTransform != null && headTarget != null)
        {
            GameObject spawnedTag = Instantiate(nameTagPrefab, uiCanvasTransform);

            ScreenSpaceFollower follower = spawnedTag.GetComponent<ScreenSpaceFollower>();

            if (follower != null)
            {
                follower.Setup(headTarget, npcIdentity.GetNpcName);
            }
        }

        if (npcIdentity != null && !string.IsNullOrEmpty(npcIdentity.GetNpcID))
        {
            QuestSceneRegistry.Instance.Register(npcIdentity.GetNpcID, transform);
        }
        string currentQuestId = QuestManager.Instance.ActiveQuest != null ? QuestManager.Instance.ActiveQuest.GetQuestID : null;
        string finishedQuestId = QuestManager.Instance.ActiveQuest != null && QuestManager.Instance.ActiveQuest.IsAllGoalsReached() ? QuestManager.Instance.ActiveQuest.GetQuestID : null;
        string previousQuestId = QuestManager.Instance.GetPreviousQuest();

        if (!string.IsNullOrEmpty(previousQuestId))
        {
            LoadDialogueTurnedInQuest(previousQuestId);
        }
        if (!string.IsNullOrEmpty(currentQuestId))
        {
            if (QuestManager.Instance.ActiveQuest.IsAllGoalsReached())
            {
                LoadDialogueFinishedQuest(currentQuestId);
            }

            else if (QuestManager.Instance.IsTalkQuestReached(npcIdentity.GetNpcID))
            {
                LoadDialogueTalkQuestProgression(currentQuestId, npcIdentity.GetNpcID);
            }

            else
            {
                LoadDialogueAcceptQuest(currentQuestId);
            }
        }
    }

    private void OnDestroy()
    {
        if (npcIdentity != null && QuestSceneRegistry.Instance != null)
        {
            QuestSceneRegistry.Instance.Unregister(npcIdentity.GetNpcID);
        }
    }

    private void LoadDialogueAcceptQuest(string id)
    {
        int index = System.Array.FindIndex(acceptedQuest, q => q.questId == id);
        if (index == -1)
        {
            return;
        }

        activeDialogue = acceptedQuest[index].activeDialogue;
    }
    
    private void LoadDialogueCurrentQuest(string id)
    {
        int index = System.Array.FindIndex(activeQuest, q => q.questId == id);
        if (index == -1)
        {
            return;
        }
        activeDialogue = activeQuest[index].activeDialogue;
    }

    private void LoadDialogueFinishedQuest(string id)
    {
        int index = System.Array.FindIndex(finishedQuest, q => q.questId == id);
        if (index == -1)
        {
            return;
        }

        activeDialogue = finishedQuest[index].activeDialogue;
    }
    private void LoadDialogueTurnedInQuest(string id)
    {
        int index = System.Array.FindIndex(turnedInQuest, q => q.questId == id);
        if (index == -1)
        {
            return;
        }
        activeDialogue = turnedInQuest[index].activeDialogue;
    }
    private void LoadDialogueTalkQuestProgression(string quest, string npcID)
    {
        if (npcID != npcIdentity.GetNpcID)
        {
            return;
        }

        int index = System.Array.FindIndex(talkQuestProgression, q => q.questId == quest);
        if (index == -1)
        {
            return;
        }

        activeDialogue = talkQuestProgression[index].activeDialogue;
    }
    private void OnGameLoad()
    {
        if (QuestManager.Instance.ActiveQuest == null) return;

        string currentQuestId = QuestManager.Instance.ActiveQuest.GetQuestID;

        if (QuestManager.Instance.ActiveQuest.IsAllGoalsReached())
        {
            LoadDialogueFinishedQuest(currentQuestId);
        }
        else if (QuestManager.Instance.IsTalkQuestReached(npcIdentity.GetNpcID))
        {
            LoadDialogueTalkQuestProgression(currentQuestId, npcIdentity.GetNpcID);
        }
        else
        {
            LoadDialogueAcceptQuest(currentQuestId);
        }
    }
}
