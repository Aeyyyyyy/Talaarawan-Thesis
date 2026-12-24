using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecordEntryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image recordIcon;
    [SerializeField] private TextMeshProUGUI recordTitleText;
    [SerializeField] private TextMeshProUGUI recordDescriptionText;

    [SerializeField] private CanvasGroup containerGroup;

    public void SetData(Records data)
    {
        if (data == null)
        {
            if (containerGroup != null)
            {
                containerGroup.alpha = 0f;
                containerGroup.blocksRaycasts = false;
            }

            this.gameObject.SetActive(false);
            return;
        }

        this.gameObject.SetActive(true);

        if (containerGroup != null)
        {
            containerGroup.alpha = 1f;
            containerGroup.blocksRaycasts = true;
        }

        if (recordIcon != null)
        {
            recordIcon.sprite = data.getRecordImage;
        }

        if (recordTitleText != null)
        {
            recordTitleText.text = data.getRecordName;
        }

        if (recordDescriptionText != null)
        {
            recordDescriptionText.text = data.getRecordDescription;
        }
    }

    public void OpenImage()
    {
        if (recordIcon != null && recordIcon.sprite != null)
        {
            ZoomInRecordImage.Instance.ShowImage(recordIcon.sprite);
        }
    }
}
