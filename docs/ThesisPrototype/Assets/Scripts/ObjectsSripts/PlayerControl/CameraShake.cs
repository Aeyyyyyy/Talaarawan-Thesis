using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] private float heavyShakeDuration = 1f;
    [SerializeField] private float heavyShakeMagnitude = 0.6f;
    [SerializeField] private float lightShakeDuration = 0.5f;
    [SerializeField] private float lightShakeMagnitude = 0.3f;
    [SerializeField] private float flinchShakeDuration = 0.1f;
    [SerializeField] private float flinchShakeMagnitude = 0.1f;
    [SerializeField] private float heavyDamageThreshold = 20f;
    [SerializeField] private float lightDamageThreshold = 5f;

    private Vector3 originalPosition;

    private void OnEnable()
    {
        GameEvents.OnPlayerDamage += TriggerShake;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDamage -= TriggerShake;
    }

    private void Start()
    {
        originalPosition = transform.localPosition;
    }

    private void TriggerShake(float damage, Vector3 sourcePos)
    {
        float shakeDuration = 0;
        float shakeMagnitude = 0;

        if (damage >= heavyDamageThreshold)
        {
            shakeDuration = heavyShakeDuration;
            shakeMagnitude = heavyShakeMagnitude;
        }
        else if (damage >= lightDamageThreshold && damage < heavyDamageThreshold)
        {
            shakeDuration = lightShakeDuration;
            shakeMagnitude = lightShakeMagnitude;
        }
        else if (damage < lightDamageThreshold)
        {
            shakeDuration = flinchShakeDuration;
            shakeMagnitude = flinchShakeMagnitude;
        }

        StartCoroutine(ShakeRoutine(shakeDuration, shakeMagnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
    }
}
