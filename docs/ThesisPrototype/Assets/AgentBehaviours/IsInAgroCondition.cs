using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsInAgro", story: "Check if boar is still in agro", category: "Conditions", id: "e5a96faa087e6b58721b8764daf653a6")]
public partial class IsInAgroCondition : Condition
{
    public BoarBehaviour controller;
    public override bool IsTrue()
    {
        if (controller == null)
        {
            controller = GameObject.GetComponent<BoarBehaviour>();
        }
        return controller.IsInAgro;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
