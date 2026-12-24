using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FindPlayer", story: "[BoarBehaviour] find [Player]", category: "Action/Find", id: "65f87dd78e84109979ffd1ce2a62127d")]
public partial class FindPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<BoarBehaviour> BoarBehaviour;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {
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

