using System.Collections;
using UnityEngine;

public class PlayerKnockback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Knockback Settings")]
    [Tooltip("Base distance or power of the knockback.")]
    [SerializeField] private float knockbackMagnitude = 5f;
    [Tooltip("How long the knockback push lasts in seconds (keeps it snappy).")]
    [SerializeField] private float knockbackDuration = 0.2f;

    private Coroutine activeKnockbackRoutine;

    private void OnEnable()
    {
        GameEvents.OnPlayerDamage += OnTakeDamage;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDamage -= OnTakeDamage;
    }

    private void OnTakeDamage(float damage, Vector3 sourcePos)
    {
        if (activeKnockbackRoutine != null)
        {
            StopCoroutine(activeKnockbackRoutine);
            if (playerMovement != null) playerMovement.SetMovementEnabled(true);
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
        }

        Vector3 pushDirection = transform.position - sourcePos;
        pushDirection.y = 0;
        if (pushDirection == Vector3.zero) pushDirection = -transform.forward;
        pushDirection.Normalize();

        float scaledPower = knockbackMagnitude + (Mathf.Sqrt(damage) * 1.5f);

        activeKnockbackRoutine = StartCoroutine(KnockBackRoutine(pushDirection * scaledPower));
    }

    private IEnumerator KnockBackRoutine(Vector3 totalPushVector)
    {
        float elapsed = 0f;

        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / knockbackDuration;
            float currentFactor = Mathf.Lerp(1f, 0f, progress * progress);

            Vector3 frameMove = totalPushVector * currentFactor * Time.deltaTime;
            controller.Move(frameMove);

            yield return null;
        }

        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(true);
        }

        activeKnockbackRoutine = null;
    }
}
