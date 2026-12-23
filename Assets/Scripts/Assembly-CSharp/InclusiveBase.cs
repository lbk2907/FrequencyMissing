using System;
using System.Xml.Serialization;
using UnityEngine;

[Serializable]
[XmlInclude(typeof(WorldData))]
[XmlInclude(typeof(LocationData))]
[XmlInclude(typeof(InteractionData))]
[XmlInclude(typeof(InteractionFlowNode))]
[XmlInclude(typeof(ActLine))]
[XmlInclude(typeof(FlowCondition))]
[XmlInclude(typeof(Condition))]
[XmlInclude(typeof(DialogChoice))]
public class InclusiveBase : ScriptableObject
{
    public int id;

    // 0xce9080
    public void Initialize(int id)
    {
        this.id = id;
    }
}
