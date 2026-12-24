using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ZoneAnnouncerManager : MonoBehaviour
{
    public static ZoneAnnouncerManager Instance;

    [SerializeField] private TextMeshProUGUI announcementText;
    [SerializeField] private CanvasGroup announcementCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float displayDuration = 3f;

    private Coroutine activeFadeRoutine;
    private string lastAnnouncement = string.Empty;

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

        if(announcementCanvasGroup != null)
        {
            announcementCanvasGroup.alpha = 0f;
        }
    }

    public void AnnounceZone(string zoneName)
    {
        if (zoneName == lastAnnouncement && announcementCanvasGroup.alpha > 0.5f)
        {
            return;
        }

        lastAnnouncement = zoneName;

        if (activeFadeRoutine != null)
        {
            StopCoroutine(activeFadeRoutine);
        }

        activeFadeRoutine = StartCoroutine(AnimateAnnouncement(zoneName));
    }

    private System.Collections.IEnumerator AnimateAnnouncement(string zoneName)
    {
        announcementText.text = zoneName;

        float time = 0f;
        
        while(time < fadeDuration)
        {
            time += Time.deltaTime;
            announcementCanvasGroup.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);
            yield return null;
        }

        announcementCanvasGroup.alpha = 1f;

        yield return new WaitForSeconds(displayDuration);

        time = 0f;

        while(time < fadeDuration)
        {
            time += Time.deltaTime;
            announcementCanvasGroup.alpha = Mathf.Lerp(1f, 0f, time / fadeDuration);
            yield return null;
        }

        announcementCanvasGroup.alpha = 0f;
    }
}
