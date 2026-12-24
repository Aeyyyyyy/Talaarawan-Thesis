using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MeeleeAttack", story: "Mob meelee attacks the player", category: "Action", id: "d857088b6063e65b1faf0df2a4ef6e4b")]
public partial class MeeleeAttackAction : Action
{
    public BoarBehaviour controller;
    protected override Status OnStart()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        controller.MeeleeAttack();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (controller.IsAttacking)
        {
            return Status.Running;
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

