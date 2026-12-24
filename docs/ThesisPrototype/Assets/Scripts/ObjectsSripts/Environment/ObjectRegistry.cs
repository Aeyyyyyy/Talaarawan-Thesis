using System.Collections.Generic;
using UnityEngine;

public class ObjectRegistry : MonoBehaviour
{
    public static ObjectRegistry Instance { get; private set; }

    private Dictionary<string, List<Transform>> registeredObjects = new Dictionary<string, List<Transform>>();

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

    public static void Register(string id, Transform objTransform)
    {
        if (Instance == null || string.IsNullOrEmpty(id) || objTransform == null) return;

        if (!Instance.registeredObjects.ContainsKey(id))
        {
            Instance.registeredObjects[id] = new List<Transform>();
        }

        if (!Instance.registeredObjects[id].Contains(objTransform))
        {
            Instance.registeredObjects[id].Add(objTransform);
        }
    }
    public static void Unregister(string id, Transform objTransform)
    {
        if (Instance == null || string.IsNullOrEmpty(id) || objTransform == null) return;

        if (Instance.registeredObjects.ContainsKey(id))
        {
            Instance.registeredObjects[id].Remove(objTransform);
        }
    }

    public Transform GetNearestTransform(string id, Vector3 searchPosition)
    {
        if (string.IsNullOrEmpty(id) || !registeredObjects.ContainsKey(id)) return null;

        List<Transform> list = registeredObjects[id];
        Transform nearest = null;
        float minDistanceSqr = Mathf.Infinity;

        for (int i = list.Count - 1; i >= 0; i--)
        {
            Transform t = list[i];

            if (t == null || !t.gameObject.activeInHierarchy)
            {
                list.RemoveAt(i);
                continue;
            }

            float distSqr = (t.position - searchPosition).sqrMagnitude;
            if (distSqr < minDistanceSqr)
            {
                minDistanceSqr = distSqr;
                nearest = t;
            }
        }

        return nearest;
    }

}
