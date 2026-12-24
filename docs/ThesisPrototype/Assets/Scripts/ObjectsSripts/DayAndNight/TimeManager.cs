using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    [Header("Settings")]
    [SerializeField] private float dayDuration = 30f;

    [Range(0, 1)]
    public float currentTime = 0.25f;
    [SerializeField] private bool isTimeLocked = false;

    [SerializeField] private GameObject sleepScreen;
    [SerializeField] private float sleepDuration = 5f;
    [SerializeField] private float forceSleepWakeUp = 4f;
    [SerializeField] private Image dimOverlay;
    [Tooltip("How long the player fights to stay awake before the final blackout.")]
    [SerializeField] private float blinkCycleDuration = 6f;
    [Tooltip("Blinking speed. Higher numbers mean faster, more panicked blinking.")]
    [SerializeField] private float blinkSpeed = 3.5f;
    [Range(0f, 1f)]
    [Tooltip("Maximum darkness reached during heavy blinks before passing out entirely.")]
    [SerializeField] private float maxBlinkOpacity = 0.85f;
    [Tooltip("How long the final eyelid drop takes to reach pitch black.")]
    [SerializeField] private float finalFadeDuration = 1.5f;
    public int dayCount = 0;

    private float elevenPM = 23f / 24f;
    private float originalDayDuration;
    private bool isSleeping = false;
    private bool isCollapsing = false;
    private int currentHourInt = -1;
    private void Awake()    
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        originalDayDuration = dayDuration;
        if (sleepScreen != null)
        {
            sleepScreen.SetActive(false);
        }
        if (dimOverlay != null)
        {
            Color c = dimOverlay.color;
            c.a = 0f;
            dimOverlay.color = c;
        }

        CheckAndTriggerHourChange(true);
    }

    private void Update()
    {
        if (isTimeLocked)
        {
            return;
        }

        if (currentTime >= elevenPM)
        {
            if (!isCollapsing)
            {
                StartCoroutine(BlinkSleepCycle());
            }
            return;
        }

        float previousTime = currentTime;
        currentTime += Time.deltaTime / (dayDuration * 60f);

        if (currentTime >= 1.0f)
        {
            currentTime -= 1.0f;
            dayCount++;
            GameEvents.TriggerNewDayStart();
        }

        CheckAndTriggerHourChange();
    }

    public int GetCurrentHour()
    {
        return Mathf.FloorToInt(currentTime * 24f) % 24;
    }

    public void CheckAndTriggerHourChange(bool forceTrigger = false)
    {
        int newHour = GetCurrentHour();

        if (forceTrigger || newHour != currentHourInt)
        {
            currentHourInt = newHour;
            GameEvents.TriggerHourChange((float)newHour);
        }
    }

    public void SleepThroughTheNight(float wakeUpTime = 4f)
    {
        if (!isSleeping) 
        {
            StopAllCoroutines();
            isCollapsing = false;
            StartCoroutine(PlayerSleep(wakeUpTime));
        }
    }

    public void setTime(float time)
    {
        float timeToUse;

        if (time > 1.0f)
        {
            timeToUse = time / 24f;
        }
        else
        {
            timeToUse = Mathf.Clamp01(time);
        }

        if (currentTime > timeToUse)
        {
            dayCount++;
            GameEvents.TriggerNewDayStart();
        }

        currentTime = timeToUse;

        CheckAndTriggerHourChange(true);
    }

    public void ToggleLockTime(bool locked)
    {
        isTimeLocked = locked;
    }

    public string getCurrentTime()
    {
        float totalHours = currentTime * 24f;
        int hours = Mathf.FloorToInt(totalHours);
        int minutes = Mathf.FloorToInt((totalHours - hours) * 60f);
        return string.Format("{0:00}:{1:00}", hours, minutes);
    }

    public void fastForwardTime(bool active)
    {
        dayDuration = active ? 0.5f : originalDayDuration;
    }

    public void triggerTimeSpeedUp(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            fastForwardTime(true);
        }
    }
    public void returnTimeSpeed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            fastForwardTime(false);
        }
    }

    private IEnumerator PlayerSleep(float wakeUpTime)
    {
        isSleeping = true;

        if (sleepScreen != null)
        {
            sleepScreen.SetActive(true);
        }

        if (dimOverlay != null)
        {
            Color c = dimOverlay.color;
            c.a = 0f;
            dimOverlay.color = c;
        }

        yield return new WaitForSeconds(sleepDuration);

        PlayerAttribute playerAttribute = UnityEngine.Object.FindAnyObjectByType<PlayerAttribute>();

        if (playerAttribute != null) 
        {
            playerAttribute.RestoreHealth(100);
        }

        dayCount++;

        currentTime = wakeUpTime / 24f;

        GameEvents.TriggerNewDayStart();

        CheckAndTriggerHourChange(true);

        if (sleepScreen != null)
        {
            sleepScreen.SetActive(false);
        }

        isSleeping = false;
        isCollapsing = false;
    }
    private IEnumerator BlinkSleepCycle()
    {
        isCollapsing = true;

        float elapsed = 0f;
        Color color = dimOverlay.color;

        while (elapsed < blinkCycleDuration)
        {
            elapsed += Time.deltaTime;

            float blinkWave = Mathf.Abs(Mathf.Sin(elapsed * blinkSpeed));

            float currentAlpha = Mathf.Lerp(0f, maxBlinkOpacity, blinkWave);

            color.a = currentAlpha;
            dimOverlay.color = color;

            yield return null;
        }

        float finalFadeElapsed = 0f;
        float startingAlpha = dimOverlay.color.a;

        while (finalFadeElapsed < finalFadeDuration)
        {
            finalFadeElapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startingAlpha, 1f, finalFadeElapsed / finalFadeDuration);
            dimOverlay.color = color;
            yield return null;
        }

        StartCoroutine(PlayerSleep(forceSleepWakeUp));
    }
}
