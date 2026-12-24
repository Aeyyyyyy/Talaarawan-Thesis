using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RandomWander", story: "WanderRandomly", category: "Action", id: "0a6b0be814bc14ff6f1d2700940d75d5")]
public partial class RandomWanderAction : Action
{
    public BoarBehaviour controller;
    protected override Status OnStart()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        controller.StartWandering();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (controller.IsWandering)
        {
            return Status.Running;
        }
            return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

