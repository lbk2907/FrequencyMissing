using UnityEngine;

public class TransitionNode : FlowNode
{
    public string targetLocation;

    // 0xce9f74
    public override InteractionFlowNode GetFlowNodeData()
    {
        InteractionTransitionNode data = ScriptableObject.CreateInstance<InteractionTransitionNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, targetLocation);
        return data;
    }
}
