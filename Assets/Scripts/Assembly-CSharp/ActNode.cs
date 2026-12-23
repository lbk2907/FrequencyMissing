using UnityEngine;

public class ActNode : FlowNode
{
    public ActLineBehaviour[] lines;
    public int sequenceNr;

    // 0xce9214
    public override InteractionFlowNode GetFlowNodeData()
    {
        ActLine[] lineData = new ActLine[lines.Length];
        for (int i = 0; i < lineData.Length; i++)
        {
            lineData[i] = ScriptableObject.CreateInstance<ActLine>();
            lineData[i].Initialize(lines[i].id, lines[i].character, lines[i].textID, lines[i].audioID);
        }
        InteractionActNode data = ScriptableObject.CreateInstance<InteractionActNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, lineData, sequenceNr);
        return data;
    }
}
