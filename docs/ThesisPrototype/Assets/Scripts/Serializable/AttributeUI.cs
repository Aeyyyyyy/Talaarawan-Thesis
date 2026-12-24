using UnityEngine;
using UnityEngine.UI;
public class AttributeUI : MonoBehaviour
{
    [SerializeField] private Slider barSlider;

    private Attribute targetAttribute;
    public void Setup(Attribute attribute)
    {
        if (targetAttribute != null)
        {
            targetAttribute.OnValueChanged -= UpdateUI;
        }
        targetAttribute = attribute;

        UpdateUI(targetAttribute.CurrentValue, targetAttribute.MaxValue);

        targetAttribute.OnValueChanged += UpdateUI;
    }

    private void UpdateUI(float current, float max)
    {
        if (barSlider != null)
        {
            barSlider.maxValue = max;
            barSlider.value = current;
        }
    }

    private void OnDestroy()
    {
        if (targetAttribute != null)
        {
            targetAttribute.OnValueChanged -= UpdateUI;
        }
    }
}
