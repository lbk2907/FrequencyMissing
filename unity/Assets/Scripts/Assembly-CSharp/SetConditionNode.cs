using UnityEngine;

public class SetConditionNode : FlowNode
{
    public string condition;
    public bool state;

    // 0xce9e0c
    public override InteractionFlowNode GetFlowNodeData()
    {
        InteractionSetConditionNode data = ScriptableObject.CreateInstance<InteractionSetConditionNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, condition, state);
        return data;
    }
}
