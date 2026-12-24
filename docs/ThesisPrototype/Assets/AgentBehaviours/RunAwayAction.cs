using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RunAway", story: "Makes the mob run away from the player", category: "Action", id: "ace48e4ef95c4542d84901d389d2fb65")]
public partial class RunAwayAction : Action
{
    public BoarBehaviour controller;
    protected override Status OnStart()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        controller.StartFleeing();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

