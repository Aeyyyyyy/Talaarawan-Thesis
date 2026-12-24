using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DiaryManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static DiaryManager Instance;

    public enum DiarySection
    {
        TableOfContent,
        SaveGame,
        Record,
        Quest,
        QuestDetails
    }

    [Header("State")]
    public DiarySection currentSection = DiarySection.TableOfContent;
    public int currentPageRecord = 0;

    [Header("References")]
    [SerializeField] private GameObject diaryUI;
    [SerializeField] private GameObject tableOfContentUI;
    [SerializeField] private GameObject saveGameUI;
    [SerializeField] private GameObject recordUI;
    [SerializeField] private RecordPageUI recordPageUI;
    [SerializeField] private GameObject questListUI;
    [SerializeField] private GameObject questDetailUI;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pageTurnedEffect;
    [SerializeField] private AudioClip diaryOpenEffect;
    [SerializeField] private AudioClip diaryCloseEffect;

    [Header("Save Slot References")]
    [SerializeField] private DiarySaveSlotUI[] diarySaveSlots;

    [Header("Swipe Settings")]
    [SerializeField] private float minSwipeDistance = 100f;
    private Vector2 touchStartPos;
    private Vector2 touchEndPos;

    public bool isDiaryOpen = false;

    [SerializeField] private List<RecordDiscovered> discoveredRecords = new List<RecordDiscovered>();

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        diaryUI.SetActive(false);
    }
    public void Update()
    {
        if (diaryUI.activeSelf && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseDiaryUI();
        }
    }

    public void TiggerOpen(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (diaryUI.activeSelf)
            {
                if (ZoomInRecordImage.Instance != null && ZoomInRecordImage.Instance.isActive)
                {
                    return;
                }
                CloseDiaryUI();
            }
            else
            {
                OpenDiaryUI();
            }
        }
    }

    public void RegisterDiscoveryToDiary(string id)
    {
        if (discoveredRecords.Exists(record => record.GetRecordID() == id))
        {
            return;
        }

        discoveredRecords.Add(new RecordDiscovered(id));
        UpdateRecordPage();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        touchStartPos = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        touchEndPos = eventData.position;
        handleSwipe();
    }

    private void handleSwipe()
    {
        float difference = touchEndPos.x - touchStartPos.x;
        if (Mathf.Abs(difference) > minSwipeDistance)
        {
            if (difference < 0)
            {
                NavigateNext();
            }
            else
            {
                NavigatePrevious();
            }
        }
    }
    public void NavigateNext()
    {
        if (currentSection == DiarySection.TableOfContent)
        {
            OpenSaveGame();
        }
        else if (currentSection == DiarySection.SaveGame)
        {
            OpenRecordUI(0);
        }
        else if (currentSection == DiarySection.Record)
        {
            float maxPage = (discoveredRecords.Count - 1) / 2f;

            if (currentPageRecord < Mathf.FloorToInt(maxPage))
            {
                currentPageRecord++;
                UpdateRecordPage();
                PlaySound(pageTurnedEffect);
            }
            else
            {
                OpenQuestUI();
            }
        }
        else if (currentSection == DiarySection.Quest)
        {
            OpenQuestDetailsUI();
        }
    }

    public void NavigatePrevious()
    {
        if (currentSection == DiarySection.QuestDetails)
        {
            OpenQuestUI();
        }
        else if (currentSection == DiarySection.Quest)
        {
            if (discoveredRecords.Count > 0)
            {
                int lastPage = (discoveredRecords.Count - 1) / 2;
                OpenRecordUI(lastPage);
                PlaySound(pageTurnedEffect);
            }
            else
            {
                OpenRecordUI(0);
            }
        }
        else if (currentSection == DiarySection.Record)
        {
            if (currentPageRecord > 0)
            {
                currentPageRecord--;
                UpdateRecordPage();
            }
            else
            {
                OpenSaveGame();
            }
        }
        else if (currentSection == DiarySection.SaveGame)
        {
            OpenTableofContent();
        }
        else if (currentSection == DiarySection.TableOfContent)
        {
           CloseDiaryUI();
        }
    }

    public void OpenDiaryUI()
    {
        if (UIStateChecker.IsAnyUIActive())
        {
            return;
        }

        if (diaryUI != null && tableOfContentUI != null)
        {
            PlaySound(diaryOpenEffect);
            currentSection = DiarySection.TableOfContent;
            diaryUI.SetActive(true);
            tableOfContentUI.SetActive(true);
            saveGameUI.SetActive(false);
            recordUI.SetActive(false);
            questDetailUI.SetActive(false);
            questListUI.SetActive(false);
            isDiaryOpen = true;

            GameEvents.TriggerUITurnOff(isDiaryOpen);
            InventoryUI.Instance.SelectorStateController(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
    }

    public void CloseDiaryUI()
    {
        if (UIStateChecker.IsAnyUIActive() && !isDiaryOpen)
        {
            return;
        }

        if (diaryUI != null)
        {
            StopCurrentSound();
            PlaySound(diaryCloseEffect);
            diaryUI.SetActive(false);
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
            isDiaryOpen = false;
            ZoomInRecordImage.Instance?.ClosePanel();
            GameEvents.TriggerUITurnOff(isDiaryOpen);
        }
    }

    public void OpenTableofContent()
    {
        if (tableOfContentUI != null)
        {
            PlaySound(pageTurnedEffect);
            currentSection = DiarySection.TableOfContent;
            tableOfContentUI.SetActive(true);
            saveGameUI.SetActive(false);
            recordUI.SetActive(false);
            questDetailUI.SetActive(false);
            questListUI.SetActive(false);
        }
    }

    public void OpenSaveGame()
    {
        if (saveGameUI != null)
        {
            PlaySound(pageTurnedEffect);
            currentSection = DiarySection.SaveGame;
            saveGameUI.SetActive(true);
            tableOfContentUI.SetActive(false);
            recordUI.SetActive(false);
            questDetailUI.SetActive(false);
            questListUI.SetActive(false);
        }

        if (diarySaveSlots != null)
        {
            foreach (var slotUI in diarySaveSlots)
            {
                if (slotUI != null) slotUI.RefreshDisplay();
            }
        }
    }

    public void OpenRecordUITrigger()
    {
        OpenRecordUI(0);
    }

    public void OpenRecordUI(int pageIndex)
    {
        if (recordUI != null)
        {
            PlaySound(pageTurnedEffect);
            currentSection = DiarySection.Record;
            currentPageRecord = pageIndex;
            recordUI.SetActive(true);
            tableOfContentUI.SetActive(false);
            saveGameUI.SetActive(false);
            questDetailUI.SetActive(false);
            questListUI.SetActive(false);

            UpdateRecordPage();
        }
    }

    private void UpdateRecordPage()
    {
        int startIndex = currentPageRecord * 2;
        int totalDiscoveries = discoveredRecords.Count;

        if (totalDiscoveries == 0 || startIndex >= totalDiscoveries)
        {
            Debug.Log("No records to display on this page.");
            recordPageUI.DisplayPageData(new List<string>());
            return;
        }

        List<string> idsToDisplay = new List<string>();

        idsToDisplay.Add(discoveredRecords[startIndex].GetRecordID());

        if (startIndex + 1 < totalDiscoveries)
        {
            idsToDisplay.Add(discoveredRecords[startIndex + 1].GetRecordID());
        }

        recordPageUI.DisplayPageData(idsToDisplay);
    }

    public void OpenQuestUI()
    {
        if (questListUI != null)
        {
            PlaySound(pageTurnedEffect);
            currentSection = DiarySection.Quest;
            questListUI.SetActive(true);
            questListUI.GetComponent<QuestPageUI>().RefreshQuestPage();
            tableOfContentUI.SetActive(false);
            saveGameUI.SetActive(false);
            recordUI.SetActive(false);
            questDetailUI.SetActive(false);
        }
    }

    public void OpenQuestDetailsUI()
    {
            if (questDetailUI != null)
            {
            PlaySound(pageTurnedEffect);
            currentSection = DiarySection.QuestDetails;
                questDetailUI.SetActive(true);
                questDetailUI.GetComponent<QuestDetailPageUI>().RefreshPage();
                tableOfContentUI.SetActive(false);
                saveGameUI.SetActive(false);
                recordUI.SetActive(false);
                questListUI.SetActive(false);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            float sfxVolume = SettingsManager.GetSFXVolume();
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }

    private void StopCurrentSound()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
