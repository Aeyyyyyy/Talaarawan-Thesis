using UnityEngine;

public class SleepingArea : MonoBehaviour
{
    [Header("Sleep Settings")]
    [SerializeField] private float earliestSleepHour = 18f;
    [SerializeField] private float wakeUpHour = 4f;

    public void TryToSleep()
    {
        if (TimeManager.Instance == null)
        {
            return;
        }

        float currentHour = TimeManager.Instance.currentTime * 24f;

        if (currentHour >= earliestSleepHour || currentHour < wakeUpHour)
        {
            TimeManager.Instance.SleepThroughTheNight(wakeUpHour);
        }
        else
        {
            WaterfallAnnouncer.Instance.Announce("It's too early to sleep.");
        }
    }
}
