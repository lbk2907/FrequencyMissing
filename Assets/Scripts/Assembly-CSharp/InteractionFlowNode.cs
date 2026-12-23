using System;
using System.Xml.Serialization;
using UnityEngine;

[Serializable]
[XmlInclude(typeof(InteractionActNode))]
[XmlInclude(typeof(InteractionDialogNode))]
[XmlInclude(typeof(InteractionGetConditionNode))]
[XmlInclude(typeof(InteractionSetConditionNode))]
[XmlInclude(typeof(InteractionCodeNode))]
[XmlInclude(typeof(InteractionTransitionNode))]
[XmlInclude(typeof(InteractionForkNode))]
public class InteractionFlowNode : InclusiveBase
{
    public int nextNode;

    // 0xce858c
    public void Initialize(int id, int nextNode)
    {
        Initialize(id);
        this.nextNode = nextNode;
    }

    // 0xce8594
    public virtual string GetNodeName()
    {
        return "InteractionFlowNode";
    }

    // 0xce85d4
    public virtual Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        onResume(nextNode);
        return null;
    }
}
