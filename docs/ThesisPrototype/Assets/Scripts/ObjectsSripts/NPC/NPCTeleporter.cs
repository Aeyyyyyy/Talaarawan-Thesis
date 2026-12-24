using UnityEngine;
using UnityEngine.AI;

public class NPCTeleporter : MonoBehaviour
{
    public static NPCTeleporter Instance { get; private set;  }

    [SerializeField] private float defaultMaxSearchRaduis = 5f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public bool TeleportNPC(NPCAgent agent, Vector3 targetPosition, Quaternion? targetRotation = null, float maxSearchRaduis = -1f)
    {
        if (agent == null)
        {
            Debug.LogWarning("[NPCTeleporter] Teleport failed: Agent reference is null.");
            return false;
        }

        agent.Stop();

        NavMeshAgent navMeshAgent = agent.GetComponent<NavMeshAgent>();
        if (navMeshAgent == null) return false;

        float radius = maxSearchRaduis > 0 ? maxSearchRaduis : defaultMaxSearchRaduis;

        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, radius, NavMesh.AllAreas))
        {
            navMeshAgent.enabled = false;

            if (targetRotation.HasValue)
            {
                agent.transform.rotation = targetRotation.Value;
            }

            Vector3 alignedPosition = hit.position;
            alignedPosition.y += navMeshAgent.baseOffset;

            navMeshAgent.enabled = true;

            bool warpSuccess = navMeshAgent.Warp(alignedPosition);

            if (warpSuccess)
            {
                navMeshAgent.velocity = Vector3.zero;
            }

            return warpSuccess;
        }

        Debug.LogWarning($"[NPCTeleporter] Could not find valid NavMesh point within {radius} units of {targetPosition} for {agent.name}.");
        return false;
    }

    private Vector3 CalculateFeetPosition(NPCAgent agent, NavMeshAgent navMeshAgent, Vector3 groundPoint)
    {
        Vector3 targetPos = groundPoint;

        targetPos.y += navMeshAgent.baseOffset;

        if (Mathf.Approximately(navMeshAgent.baseOffset, 0f))
        {
            BoxCollider boxCollider = agent.GetComponent<BoxCollider>();
            if (boxCollider != null)
            {
                float halfHeight = (boxCollider.size.y * 0.5f) - boxCollider.center.y;
                if (halfHeight > 0f)
                {
                    targetPos.y += halfHeight;
                }
            }
        }

        return targetPos;
    }

    public bool TeleportByID(string npcID, Vector3 targetPosition, Quaternion? targetRotation = null, float maxSearchRaduis = -1f)
    {
        NPCAgent agent = GetAgentFromManager(npcID);

        if (agent != null)
        {
            return TeleportNPC(agent, targetPosition, targetRotation, maxSearchRaduis);
        }

        Debug.LogWarning($"[NPCTeleporter] Teleport failed: No NPC found with ID '{npcID}'.");
        return false;
    }

    public bool TeleportByID(string npcID, Transform targetTransform, float maxSearchRaduis = -1f)
    {
        if (targetTransform == null)
        {
            Debug.LogWarning("[NPCTeleporter] Teleport failed: Target transform is null.");
            return false;
        }
        return TeleportByID(npcID, targetTransform.position, targetTransform.rotation, maxSearchRaduis);
    }

    private NPCAgent GetAgentFromManager(string npcID)
    {
        if (NPCMovementManager.Instance == null)
        {
            return null;
        }

        return NPCMovementManager.Instance.GetAgent(npcID);
    }
}
