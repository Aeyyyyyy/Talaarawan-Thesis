using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class DiarySaveSlotUI : MonoBehaviour
{
    [SerializeField] private int slotIndex;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dayCountText;
    //[SerializeField] private Image genderImage;
    [SerializeField] private TextMeshProUGUI emptySlotText;
    [SerializeField] private GameObject savePanel;
    private static DiarySaveSlotUI pendingTargetSlot;

    [SerializeField] private Sprite maleSprite;
    [SerializeField] private Sprite femaleSprite;

    private void Start()
    {
        if (savePanel != null)
        {
            CancelOverwrite();
        }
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

    public void OnClickSaveSlot()
    {
        GameSessionData.currentSaveSlot = slotIndex;
        pendingTargetSlot = this;

        SaveSlotHeader header = SaveSlotManager.GetSlotHeader(slotIndex);

        if (header.exists)
        {
            if (savePanel != null)
            {
                savePanel.SetActive(true);
            }
        }
        else
        {
            ExecuteSave();
        }
    }

    public void ConfirmOverwrite()
    {
        if (savePanel != null)
        {
            savePanel.SetActive(false);
        }
        if (pendingTargetSlot != null)
        {
            pendingTargetSlot.ExecuteSave();
        }
    }

    public void CancelOverwrite()
    {
        if (savePanel != null)
        {
            savePanel.SetActive(false);
        }
        pendingTargetSlot = null;
    }

    private void ExecuteSave()
    {
        GameSessionData.currentSaveSlot = slotIndex;
        GameEvents.TriggerGameSave();
        RefreshDisplay();

        if (savePanel != null)
        {
            savePanel.SetActive(false);
        }
        Debug.Log($"Save slot {slotIndex} saved successfully.");
    }
}
