public class DialogChoiceBehaviour : BaseBehaviour
{
    public string textID;
    public string audioID;
    public FlowNode targetNode;
    public ConditionBehaviour[] conditions;

    // 0xce9efc
    public void Initialize(int id, string textID, string audioID, FlowNode targetNode, ConditionBehaviour[] conditions)
    {
        this.id = id;
        this.textID = textID;
        this.audioID = audioID;
        this.targetNode = targetNode;
        this.conditions = conditions;
    }
}
