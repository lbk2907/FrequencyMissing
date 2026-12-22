using UnityEngine;

public class CodeNode : FlowNode
{
    public string target;
    public string function;

    // 0xce9408
    public override InteractionFlowNode GetFlowNodeData()
    {
        InteractionCodeNode data = ScriptableObject.CreateInstance<InteractionCodeNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, target, function);
        return data;
    }
}
