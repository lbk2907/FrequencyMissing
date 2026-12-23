using System;

[Serializable]
public class FlowCondition : InclusiveBase
{
    public Condition[] conditions;
    public int targetNode;

    // 0xce9044
    public void Initialize(int id, Condition[] conditions, int targetNode)
    {
        Initialize(id);
        this.conditions = conditions;
        this.targetNode = targetNode;
    }

    // 0xce89cc
    public bool Evaluate()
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
