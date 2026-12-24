using System.Collections.Generic;
using UnityEngine;
using System;

public class NPCMovementManager : MonoBehaviour
{
    public static NPCMovementManager Instance { get; private set; }

        private Dictionary<string, NPCAgent> registeredAgents = new Dictionary<string, NPCAgent>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterAgent(string npcID, NPCAgent agent)
    {
        if (string.IsNullOrEmpty(npcID) || agent == null) return;
        registeredAgents[npcID] = agent;
    }

    public void UnregisterAgent(string npcID)
    {
        if (registeredAgents.ContainsKey(npcID))
        {
            registeredAgents.Remove(npcID);
        }
    }

    public NPCAgent GetAgent(string npcID)
    {
        if (string.IsNullOrEmpty(npcID))
        {
            Debug.LogWarning("[NPCMovementManager] GetAgent failed: Provided NPC ID is null or empty.");
            return null;
        }

        if (registeredAgents.TryGetValue(npcID, out NPCAgent agent))
        {
            return agent;
        }

        Debug.LogWarning($"[NPCMovementManager] Agent with ID '{npcID}' was not found in registered agents.");
        return null;
    }

    public void CommandMove(string npcID, Transform targetLocation, Action onArrival = null, bool requiresFollower = false)
    {
        if (targetLocation == null) return;
        CommandMove(npcID, targetLocation.position, targetLocation.rotation, onArrival, requiresFollower);
    }

    public void CommandMove(string npcID, Vector3 targetPosition, Action onArrival = null, bool requiresFollower = false)
    {
        if (registeredAgents.TryGetValue(npcID, out NPCAgent agent) && agent != null)
        {
            agent.MoveTowards(targetPosition, null, onArrival, requiresFollower);
        }
    }

    public void CommandMove(string npcID, Vector3 targetPosition, Quaternion targetRotation, Action onArrival = null, bool requiresFollower = false)
    {
        if (registeredAgents.TryGetValue(npcID, out NPCAgent agent) && agent != null)
        {
            agent.MoveTowards(targetPosition, targetRotation, onArrival, requiresFollower);
        }
    }

    public void CommandMoveAndLookAt(string npcID, Vector3 targetPosition, Vector3 lookAtPosition, Action onArrival = null, bool requiresFollower = false)
    {
        Vector3 direction = (lookAtPosition - targetPosition).normalized;
        direction.y = 0; // Maintain horizontal plane rotation

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            CommandMove(npcID, targetPosition, targetRotation, onArrival, requiresFollower);
        }
        else
        {
            CommandMove(npcID, targetPosition, onArrival, requiresFollower);
        }
    }

    public void PauseNPC(string npcID)
    {
        if (registeredAgents.TryGetValue(npcID, out NPCAgent agent))
        {
            agent.Pause();
        }
    }

    public void ResumeNPC(string npcID)
    {
        if (registeredAgents.TryGetValue(npcID, out NPCAgent agent))
        {
            agent.Resume();
        }
    }

    public void StopNPC(string npcID)
    {
        if (registeredAgents.TryGetValue(npcID, out NPCAgent agent))
        {
            agent.Stop();
        }
    }

    public void PauseAllNPCs()
    {
        foreach (var agent in registeredAgents.Values)
        {
            agent.Pause();
        }
    }

    public void ResumeAllNPCs()
    {
        foreach (var agent in registeredAgents.Values)
        {
            agent.Resume();
        }
    }

    public void StopAllNPCs()
    {
        foreach (var agent in registeredAgents.Values)
        {
            agent.Stop();
        }
    }
}
