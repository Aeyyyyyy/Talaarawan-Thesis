using System;
using UnityEngine;

[Serializable]
public class Attribute
{
    [SerializeField] private float maxValue;
    private float currentValue;

    public event Action<float, float> OnValueChanged;

    public float MaxValue
    {
        get => maxValue;
        set
        {
            maxValue = Mathf.Max(0.1f, value);

            if (currentValue > maxValue)
            {
                currentValue = maxValue;
            }

            OnValueChanged?.Invoke(currentValue, maxValue);
        }
    }

    public float CurrentValue
    {
        get => currentValue;
        set
        {
            currentValue = Mathf.Clamp(value, 0, maxValue);
            OnValueChanged?.Invoke(currentValue, maxValue);
        }
    }

    public void Initialize()
    {
        currentValue = maxValue;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }
}
