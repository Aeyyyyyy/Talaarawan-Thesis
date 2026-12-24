using System;
using System.Collections;
using UnityEngine;

public class PlayerAttribute : MonoBehaviour
{
    public static PlayerAttribute Instance { get; private set; }
    public enum HungerState
    {
        Full,
        Starving
    }
    [Header("Attributes")]
    public Attribute health;
    public Attribute hunger;
    public HungerState hungerState;

    [Header("Hunger Settings")]
    [SerializeField] private float starvingThreshold = 0.2f;

    [Header("References")]
    [SerializeField] private AttributeUI healthBar;
    [SerializeField] private AttributeUI hungerBar;
    [SerializeField] private GameObject passOutScreen;

    [Header("Pass Out Settings")]
    [SerializeField] private float passOutDuration = 3f;
    [SerializeField] private string currentRespawnID = "tp_respawn";
    private bool isPassingOut = false;
    private bool eyeShutOff = false;
    public bool IsPassingOut => isPassingOut;
    public bool EyeShutOff => eyeShutOff;
    public string GetCurrentRespawnID() => currentRespawnID;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (health.CurrentValue <= 0) health.Initialize();
        if (hunger.CurrentValue <= 0) hunger.Initialize();

        RefreshUI();
        passOutScreen.SetActive(false);
    }

    private void Update()
    {

    }

    public void RefreshUI()
    {
        if (healthBar != null) healthBar.Setup(health);
        if (hungerBar != null) hungerBar.Setup(hunger);
    }

    public void RestoreHealth(float amount)
    {
        health.CurrentValue = Mathf.Min(health.CurrentValue + amount, health.MaxValue);
    }

    public void RestoreHunger(float amount)
    {
        hunger.CurrentValue = Mathf.Min(hunger.CurrentValue + amount, hunger.MaxValue);
        EvaluateHungerState();
    }

    public void TakeDamage(float damage, Vector3 damageSource, bool triggerKnockBack = true)
    {
        if (isPassingOut)
        {
            return;
        }

        health.CurrentValue -= damage;
        if (triggerKnockBack)
        {
            GameEvents.TriggerPlayerDamage(damage, damageSource);
        }
        
        if (health.CurrentValue <= 0)
        {
            health.CurrentValue = 0;
            StartCoroutine(PlayerPassout());
        }
    }

    public void ConsumeHunger(float amount)
    {
        if (isPassingOut || hunger.CurrentValue <= 0)
        {
            return;
        }

        hunger.CurrentValue -= amount;

        EvaluateHungerState();

        if (hunger.CurrentValue <= 0)
        {
            hunger.CurrentValue = 0;
            StartCoroutine(PlayerPassout());
        }
    }

    private void EvaluateHungerState()
    {
        float starvingValue = hunger.MaxValue * starvingThreshold;
        HungerState newState = (hunger.CurrentValue <= starvingValue) ? HungerState.Starving : HungerState.Full;

        if (newState != hungerState)
        {
            hungerState = newState;

            if (hungerState == HungerState.Starving)
            {
                GameEvents.TriggerPlayerStarve();
            }
        }
    }
    public void SetRespawnID(string newRespawnID)
    {
        currentRespawnID = newRespawnID;
        Debug.Log($"[PlayerAttribute] Passout respawn point updated to: {currentRespawnID}");
    }

    public IEnumerator PlayerPassout()
    {
        isPassingOut = true;
        GameEvents.TriggerUITurnOff(true);

        if (passOutScreen != null)
        {
            passOutScreen.SetActive(true);
            eyeShutOff = true;
        }

        GameEvents.TriggerPlayerPassout();

        yield return new WaitForSeconds(passOutDuration);
        hunger.CurrentValue = hunger.MaxValue * 0.3f;
        health.CurrentValue = health.MaxValue * 0.5f;

        TeleportPlayerManager.Instance.TeleportPlayer(currentRespawnID);

        RefreshUI();
        EvaluateHungerState();

        if (passOutScreen != null)
        {
            passOutScreen.SetActive(false);
            eyeShutOff = false;
        }

        isPassingOut = false;
        GameEvents.TriggerUITurnOff(false);
    }
}
