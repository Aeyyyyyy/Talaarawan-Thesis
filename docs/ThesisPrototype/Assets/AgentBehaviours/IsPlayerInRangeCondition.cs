using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPlayerInRange", story: "Check if player is in range of the mob", category: "Conditions", id: "48a69c310063c5ef8cf69d24baddb889")]
public partial class IsPlayerInRangeCondition : Condition
{
    public BoarBehaviour controller;
    public override bool IsTrue()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        return controller.IsPlayerInChargeRange && controller.CanCharge;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
