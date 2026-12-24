using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Stunned", story: "Boar in stunned state", category: "Action", id: "17d9339229fbfe1e150ee3a5b6bdb2a3")]
public partial class StunnedAction : Action
{
    public BoarBehaviour controller;
    protected override Status OnStart()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        controller.StartStun();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (controller.IsExhausted)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

