using System;

[Serializable]
public class InteractionData : InclusiveBase
{
    public string interactionName;
    public InteractionFlowNode[] flowNodes;
    public Condition[] conditions;

    // 0xce9088
    public void Initialize(int id, string interactionName, InteractionFlowNode[] flowNodes, Condition[] conditions)
    {
        Initialize(id);
        this.interactionName = interactionName;
        this.flowNodes = flowNodes;
        this.conditions = conditions;
    }

    // 0xce90d4
    public int GetPlayID()
    {
        if (flowNodes != null && flowNodes.Length != 0)
        {
            return flowNodes[0].id;
        }
        return -1;
    }

    // 0xce9110
    public bool EvaluateCondition()
    {
        for (int i = 0; i < conditions.Length; i++)
        {
            if (!conditions[i].Evaluate())
            {
                return false;
            }
        }
        return true;
    }
}
