using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsPlayerInPursueRange", story: "Check for pursue range", category: "Conditions", id: "1ee1cb1877a17cbc1cf33745ccfc26ef")]
public partial class IsPlayerInPursueRangeCondition : Condition
{
    public BoarBehaviour controller;
    public override bool IsTrue()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        return !controller.IsPlayerTooFar;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
