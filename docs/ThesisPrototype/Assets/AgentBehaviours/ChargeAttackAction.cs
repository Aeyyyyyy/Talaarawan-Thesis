using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChargeAttack", story: "Initiate Boar Charge Attack", category: "Action", id: "a6933eee642d06041b6770647b013335")]
public partial class ChargeAttackAction : Action
{
    public BoarBehaviour controller;
    protected override Status OnStart()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        controller.StartCharge();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (controller.IsCharging)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

