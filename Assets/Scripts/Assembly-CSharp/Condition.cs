using System;

[Serializable]
public class Condition : InclusiveBase
{
    public string conditionID;
    public bool evaluationState;

    // 0xce8f38
    public void Initialize(int id, string conditionID, bool evaluationState)
    {
        Initialize(id);
        this.conditionID = conditionID;
        this.evaluationState = evaluationState;
    }

    // 0xce8f6c
    public bool Evaluate()
    {
        return LocationManager.instance.GetCondition(conditionID) == evaluationState;
    }
}
