using UnityEngine;
using UnityEngine.UI;

public class WaterfallAnnouncer : MonoBehaviour
{
    public static WaterfallAnnouncer Instance { get; private set; }

    [Header("UI Setup")]
    [SerializeField] private Transform bannerContainer;
    [SerializeField] private GameObject bannerPrefab;

    [Header("Settings")]
    [SerializeField] private float defaultdisplayDuration = 3f;
    [SerializeField] private int maxVisibleBanners = 5;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Announce(string message, float duration = -1f)
    {
        if (bannerPrefab == null || bannerContainer == null) return;

        if (bannerContainer.childCount >= maxVisibleBanners)
        {
            Transform oldestChild = bannerContainer.GetChild(0);
            oldestChild.SetParent(null);
            Destroy(oldestChild.gameObject);
        }

        GameObject bannerObj = Instantiate(bannerPrefab, bannerContainer);
        if (bannerObj.TryGetComponent(out AnnouncementBanner banner))
        {
            float displayDuration = duration > 0 ? duration : defaultdisplayDuration;
            banner.Setup(message, displayDuration);
        }

        if (bannerContainer is RectTransform rectTransform)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }
    }
}