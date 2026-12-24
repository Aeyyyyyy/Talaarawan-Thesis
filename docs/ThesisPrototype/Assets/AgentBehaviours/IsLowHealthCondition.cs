using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsLowHealth", story: "Check if boar is low health", category: "Conditions", id: "475f032b6ddb52954778266497237991")]
public partial class IsLowHealthCondition : Condition
{
    public BoarBehaviour controller;
    public override bool IsTrue()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }

        return controller.IsLowHealth;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
