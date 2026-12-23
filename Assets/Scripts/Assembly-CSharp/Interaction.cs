using UnityEngine;

public class Interaction : BaseBehaviour
{
    public string interactionName;
    public FlowNode[] flowNodes;
    public ConditionBehaviour[] conditionBehaviours;

    // 0xcea048
    public InteractionData GetInteractionData()
    {
        InteractionFlowNode[] flowNodeData = new InteractionFlowNode[flowNodes.Length];
        for (int i = 0; i < flowNodeData.Length; i++)
        {
            flowNodeData[i] = flowNodes[i].GetFlowNodeData();
        }
        Condition[] conditions = new Condition[conditionBehaviours.Length];
        for (int i = 0; i < conditions.Length; i++)
        {
            Condition condition = ScriptableObject.CreateInstance<Condition>();
            condition.Initialize(conditionBehaviours[i].id, conditionBehaviours[i].conditionID, conditionBehaviours[i].evaluationState);
            conditions[i] = condition;
        }
        InteractionData data = ScriptableObject.CreateInstance<InteractionData>();
        data.Initialize(id, interactionName, flowNodeData, conditions);
        return data;
    }
}
