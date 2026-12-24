using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questTitleText;
    [SerializeField] private Image statusImage;

    public void Setup(string quest, Sprite icon)
    {
        questTitleText.text = quest;
        statusImage.sprite = icon;
    }
}
