using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadMenu : MonoBehaviour
{
    [SerializeField] private int slotIndex;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dayCountText;
    //[SerializeField] private Image genderImage;
    [SerializeField] private TextMeshProUGUI emptySlotText;

    [SerializeField] private Sprite maleSprite;
    [SerializeField] private Sprite femaleSprite;

    [SerializeField] private string worldSceneName = "World";
    [SerializeField] private GameObject loadFailedText;

    private void Start()
    {
        RefreshDisplay();
    }

    public void RefreshDisplay()
    {
        SaveSlotHeader header = SaveSlotManager.GetSlotHeader(slotIndex);

        if (header.exists)
        {
            IsEmpty(false);
            nameText.text = header.saveName;
            dayCountText.text = $"Day {header.dayCount}";

            //if (string.Equals(header.gender, "Male", System.StringComparison.OrdinalIgnoreCase))
            //{
            //    genderImage.sprite = maleSprite;
            //}
            //else
            //{
            //    genderImage.sprite = femaleSprite;
            //}
        }
        else
        {
            IsEmpty(true);
        }
    }

    private void IsEmpty(bool isEmpty)
    {
        if (isEmpty)
        {
            emptySlotText.gameObject.SetActive(true);
            nameText.gameObject.SetActive(false);
            dayCountText.gameObject.SetActive(false);
            //genderImage.gameObject.SetActive(false);
        }
        else
        {
            emptySlotText.gameObject.SetActive(false);
            nameText.gameObject.SetActive(true);
            dayCountText.gameObject.SetActive(true);
            //genderImage.gameObject.SetActive(true);
        }
    }

    public void OnLoadGame()
    {
        SaveSlotHeader header = SaveSlotManager.GetSlotHeader(slotIndex);
        if (!header.exists)
        {
            Debug.LogWarning($"[LoadMenu] Cannot load slot {slotIndex}: Slot is empty!");
            return;
        }

        GameSessionData.currentSaveSlot = slotIndex;

        SaveData loadedData = SaveSystem.LoadGame(slotIndex);
        if (loadedData == null && SaveSystem.SlotExists(slotIndex))
        {
            Debug.LogError($"[LoadMenu] Save slot {slotIndex} has been tampered with or corrupted!");

            GameSessionData.loadFailed = true;
            if (loadFailedText != null)
            {
                StartCoroutine(ShowLoadErrorRoutine());
            }
            return;
        }

        GameSessionData.isNewGame = false;
        GameSessionData.loadFailed = false;
        if (loadFailedText != null)
        {
            loadFailedText.SetActive(false);
        }

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(worldSceneName);
        }
        else
        {
            SceneManager.LoadScene(worldSceneName);
        }
    }

    private IEnumerator ShowLoadErrorRoutine()
    {
        loadFailedText.SetActive(true);
        yield return new WaitForSeconds(3f);
        loadFailedText.SetActive(false);
        GameSessionData.loadFailed = false;
    }
}
