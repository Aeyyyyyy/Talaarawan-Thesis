using System;
using System.Collections.Generic;
using UnityEngine;

public class WorldStreamManager : MonoBehaviour
{
    public static WorldStreamManager Instance { get; private set; }

    [Header("Tracking Settings")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float checkInterval = 0.5f;
    [SerializeField] private float loadMargin = 15f;

    private readonly List<IProximityStreamable> registeredSpawners = new List<IProximityStreamable>();
    private float timer;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (playerTransform == null && Camera.main != null)
        {
            playerTransform = Camera.main.transform;
        }
    }

    public void RegisterSpawner(IProximityStreamable spawner)
    {
        if (!registeredSpawners.Contains(spawner))
        {
            registeredSpawners.Add(spawner);
        }
    }

    public void UnregisterSpawner(IProximityStreamable spawner)
    {
        registeredSpawners.Remove(spawner);
    }

    private void Update()
    {
        if (playerTransform == null) return;

        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            timer = 0f;
            ProcessStreamingPass();
        }
    }

    private void ProcessStreamingPass()
    {
        Debug.Log($"[WorldStreamManager] Processing pass for {registeredSpawners.Count} spawners.");

        Vector3 playerPos = playerTransform.position;

        for (int i = 0; i < registeredSpawners.Count; i++)
        {
            IProximityStreamable spawner = registeredSpawners[i];

            Bounds expandedBounds = spawner.SpawnerBounds;
            expandedBounds.Expand(loadMargin * 2f);

            bool inRange = expandedBounds.Contains(playerPos);

            spawner.SetStreamState(inRange, playerPos);
        }
    }
}