using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsExhausted", story: "Check if mob is exhausted", category: "Conditions", id: "0eb792c34190e76b0ac5151a90cf2736")]
public partial class IsExhaustedCondition : Condition
{
    public BoarBehaviour controller;

    public override bool IsTrue()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        return controller.IsStaminaEmpty;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
