using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPlayerInMeelee", story: "Check if player is in meelee range", category: "Conditions", id: "811a376f0c806852eeeb18236ab48e7c")]
public partial class IsPlayerInMeeleeCondition : Condition
{
    public BoarBehaviour controller;
    public override bool IsTrue()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        return controller.IsPlayerInMeleeRange && controller.CanAttack;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
