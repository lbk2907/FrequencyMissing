using System;
using UnityEngine;

[Serializable]
public class InteractionGetConditionNode : InteractionFlowNode
{
    public FlowCondition[] conditions;

    // 0xce88b4
    public void Initialize(int id, int nextNode, FlowCondition[] conditions)
    {
        Initialize(id, nextNode);
        this.conditions = conditions;
    }

    // 0xce88c8
    public override string GetNodeName()
    {
        return "InteractionGetConditionNode";
    }

    // 0xce8908: the last condition that holds decides
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        for (int i = conditions.Length - 1; i >= 0; i--)
        {
            if (conditions[i].Evaluate())
            {
                onResume(conditions[i].targetNode);
                return null;
            }
        }
        onResume(nextNode);
        return null;
    }
}
