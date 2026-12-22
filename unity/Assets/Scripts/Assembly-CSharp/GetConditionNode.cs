using UnityEngine;

public class GetConditionNode : FlowNode
{
    public FlowConditionBehaviour[] conditions;

    // 0xce9a38
    public override InteractionFlowNode GetFlowNodeData()
    {
        FlowCondition[] conditionData = new FlowCondition[conditions != null ? conditions.Length : 0];
        for (int i = 0; i < conditionData.Length; i++)
        {
            FlowCondition condition = ScriptableObject.CreateInstance<FlowCondition>();
            condition.Initialize(conditions[i].id, conditions[i].GetConditions(), conditions[i].targetNode != null ? conditions[i].targetNode.id : -1);
            conditionData[i] = condition;
        }
        InteractionGetConditionNode data = ScriptableObject.CreateInstance<InteractionGetConditionNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, conditionData);
        return data;
    }
}
