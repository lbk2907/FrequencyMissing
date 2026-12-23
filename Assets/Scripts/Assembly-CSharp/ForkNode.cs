using UnityEngine;

public class ForkNode : FlowNode
{
    public FlowNode firstTimeTargetNode;

    // 0xce992c
    public override InteractionFlowNode GetFlowNodeData()
    {
        InteractionForkNode data = ScriptableObject.CreateInstance<InteractionForkNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, firstTimeTargetNode == null ? -1 : firstTimeTargetNode.id);
        return data;
    }
}
