using UnityEngine;

public class FlowConditionBehaviour : BaseBehaviour
{
    public ConditionBehaviour[] conditions;
    public FlowNode targetNode;

    // 0xce9ca4
    public Condition[] GetConditions()
    {
        Condition[] conditionData = new Condition[conditions.Length];
        for (int i = 0; i < conditionData.Length; i++)
        {
            conditionData[i] = ScriptableObject.CreateInstance<Condition>();
            conditionData[i].Initialize(conditions[i].id, conditions[i].conditionID, conditions[i].evaluationState);
        }
        return conditionData;
    }
}
