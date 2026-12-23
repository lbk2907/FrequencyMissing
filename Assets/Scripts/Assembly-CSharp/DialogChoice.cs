using System;

[Serializable]
public class DialogChoice : InclusiveBase
{
    public string textID;
    public string audioID;
    public int targetNode;
    public Condition[] conditions;

    // 0xce8fe0
    public void Initialize(int id, string textID, string audioID, int targetNode, Condition[] conditions)
    {
        Initialize(id);
        this.textID = textID;
        this.audioID = audioID;
        this.targetNode = targetNode;
        this.conditions = conditions;
    }
}
