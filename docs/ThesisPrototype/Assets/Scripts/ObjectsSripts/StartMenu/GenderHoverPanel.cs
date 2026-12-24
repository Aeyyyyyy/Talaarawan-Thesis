using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GenderHoverPanel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Panel Expand Settings")]
    [SerializeField] private float normalFlexWidth = 1f;
    [SerializeField] private float expandedFlexWidth = 2.5f;

    [Header("Inner Image Expand Settings")]
    [SerializeField] private RectTransform characterImageRect;
    [SerializeField] private Vector3 normalImageScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private Vector3 expandedImageScale = new Vector3(1.25f, 1.25f, 1f);

    [Header("Animation Speed")]
    [SerializeField] private float smoothSpeed = 10f;

    private LayoutElement layoutElement;
    private float targetFlex;
    private Vector3 targetScale;

    private void Awake()
    {
        layoutElement = GetComponent<LayoutElement>();

        targetFlex = normalFlexWidth;
        targetScale = normalImageScale;

        layoutElement.flexibleWidth = normalFlexWidth;
        if (characterImageRect != null)
        {
            characterImageRect.localScale = normalImageScale;
        }
    }

    private void Update()
    {
        layoutElement.flexibleWidth = Mathf.Lerp(layoutElement.flexibleWidth, targetFlex, Time.deltaTime * smoothSpeed);

        if (characterImageRect != null)
        {
            characterImageRect.localScale = Vector3.Lerp(characterImageRect.localScale, targetScale, Time.deltaTime * smoothSpeed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetFlex = expandedFlexWidth;
        targetScale = expandedImageScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetFlex = normalFlexWidth;
        targetScale = normalImageScale;
    }
}
