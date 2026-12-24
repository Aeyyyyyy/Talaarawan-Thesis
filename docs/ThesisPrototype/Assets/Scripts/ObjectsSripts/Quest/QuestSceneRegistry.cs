using System.Collections.Generic;
using UnityEngine;

public class QuestSceneRegistry : MonoBehaviour
{
    public static QuestSceneRegistry Instance;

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

    private Dictionary<string, Transform> activeAnchor = new Dictionary<string, Transform>();
    [SerializeField] private List<Transform> anchorList = new List<Transform>();

    public void Register(string id, Transform transform)
    {
        if (string.IsNullOrEmpty(id) || transform == null)
        {
            return;
        }

        if (!activeAnchor.ContainsKey(id))
        {
            activeAnchor.Add(id, transform);
            if (!anchorList.Contains(transform))
            {
                anchorList.Add(transform);
            }
        }
        else
        {
            activeAnchor[id] = transform;
        }
    }

    public void Unregister(string id)
    {
        if (activeAnchor.ContainsKey(id))
        {
            activeAnchor.Remove(id);
        }
    }

    public Transform GetTransform(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }
        
        activeAnchor.TryGetValue(id, out Transform transform);
        return transform;
    }
}
