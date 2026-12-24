using UnityEngine;

public class QuestAreaAnchor : MonoBehaviour
{
    [SerializeField] private string anchorId;

    private void Start()
    {
        RegisterAnchor();
    }
    private void OnEnable()
    {
        if (QuestSceneRegistry.Instance != null && !string.IsNullOrEmpty(anchorId))
        {
            RegisterAnchor();
        }
    }

    private void OnDisable()
    {
        if (QuestSceneRegistry.Instance != null && !string.IsNullOrEmpty(anchorId))
        {
            QuestSceneRegistry.Instance.Unregister(anchorId);
        }
    }

    private void RegisterAnchor()
    {
        if (string.IsNullOrEmpty(anchorId))
        {
            Debug.LogWarning($"[QuestAreaAnchor] anchorId is empty on GameObject: {gameObject.name}", gameObject);
            return;
        }

        if (QuestSceneRegistry.Instance != null)
        {
            QuestSceneRegistry.Instance.Register(anchorId, transform);
            Debug.Log($"[QuestAreaAnchor] Registered '{anchorId}' to QuestSceneRegistry.", gameObject);
        }
        else
        {
            Debug.LogError($"[QuestAreaAnchor] QuestSceneRegistry.Instance is NULL when trying to register '{anchorId}'.", gameObject);
        }
    }
}
