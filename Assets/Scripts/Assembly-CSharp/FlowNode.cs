using UnityEngine;

public class FlowNode : BaseBehaviour
{
    public FlowNode nextNode;

    // 0xce9870
    public virtual InteractionFlowNode GetFlowNodeData()
    {
        InteractionFlowNode data = ScriptableObject.CreateInstance<InteractionFlowNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id);
        return data;
    }
}
