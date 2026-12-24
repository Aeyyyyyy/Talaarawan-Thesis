using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PursuePlayer", story: "Chase the player to get in charging range again", category: "Action", id: "14540cf54e77f62a739a7ae182732359")]
public partial class PursuePlayerAction : Action
{
    public BoarBehaviour controller;
    protected override Status OnStart()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        controller.StartChasing();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (controller.IsChasing)
        {
            return Status.Running;
        }
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

