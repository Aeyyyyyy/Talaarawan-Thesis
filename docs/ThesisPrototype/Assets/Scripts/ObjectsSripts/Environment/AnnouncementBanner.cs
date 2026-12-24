using System.Collections;
using TMPro;
using UnityEngine;

public class AnnouncementBanner : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI announcementText;
    [SerializeField] private CanvasGroup canvasGroup;

    public void Setup(string message, float duration = 3f)
    {
        if (announcementText != null) announcementText.text = message;

        StartCoroutine(FadeAndDestroy(duration));
    }

    private IEnumerator FadeAndDestroy(float displayDuration)
    {
        yield return new WaitForSeconds(displayDuration);

        float fadeTime = 0.5f;
        float elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeTime);
            }
            yield return null;
        }

        Destroy(gameObject);
    }
}
