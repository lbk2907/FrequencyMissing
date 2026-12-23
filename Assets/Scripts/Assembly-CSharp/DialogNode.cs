using UnityEngine;

public class DialogNode : FlowNode
{
    public DialogChoiceBehaviour[] choices;
    public int sequenceNr;

    // 0xce94dc
    public override InteractionFlowNode GetFlowNodeData()
    {
        DialogChoice[] choiceData = new DialogChoice[choices != null ? choices.Length : 0];
        for (int i = 0; i < choiceData.Length; i++)
        {
            DialogChoice choice = ScriptableObject.CreateInstance<DialogChoice>();
            Condition[] conditions = new Condition[choices[i].conditions.Length];
            for (int j = 0; j < conditions.Length; j++)
            {
                Condition condition = ScriptableObject.CreateInstance<Condition>();
                condition.Initialize(choices[i].conditions[j].id, choices[i].conditions[j].conditionID, choices[i].conditions[j].evaluationState);
                conditions[j] = condition;
            }
            choice.Initialize(choices[i].id, choices[i].textID, choices[i].audioID, choices[i].targetNode != null ? choices[i].targetNode.id : -1, conditions);
            choiceData[i] = choice;
        }
        InteractionDialogNode data = ScriptableObject.CreateInstance<InteractionDialogNode>();
        data.Initialize(id, nextNode == null ? -1 : nextNode.id, choiceData, sequenceNr);
        return data;
    }
}
