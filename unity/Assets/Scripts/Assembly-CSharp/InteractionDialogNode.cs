using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class InteractionDialogNode : InteractionFlowNode
{
    public DialogChoice[] choices;
    public int sequenceNr;
    private int dialogChoice = -1;

    // 0xce80cc
    public void Initialize(int id, int nextNode, DialogChoice[] choices, int sequenceNr)
    {
        Initialize(id, nextNode);
        this.choices = choices;
        this.sequenceNr = sequenceNr;
    }

    // 0xce8100
    public override string GetNodeName()
    {
        return "InteractionDialogNode";
    }

    // 0xce8140
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        onResume(nextNode);
        return proxy.StartCoroutine(PlayRoutine(onResume));
    }

    // 0xce8198, MoveNext 0xce8264
    public IEnumerator PlayRoutine(Action<int> onResume)
    {
        DialogManager.instance.SetUpDialog(choices, OnDialogChoice);
        dialogChoice = -1;
        InputManager.SetDialogState(true);
        while (dialogChoice < 0)
        {
            yield return null;
        }
        InputManager.SetDialogState(false);
        if (SaveManager.GetBool(LocationManager.instance.levelName + "_" + choices[dialogChoice].targetNode.ToString() + "_CHOSEN"))
        {
            // an empty analytics call stood here
            _ = AnalyticsManager.Instance;
        }
        else
        {
            _ = AnalyticsManager.Instance;
            SaveManager.SetBool(LocationManager.instance.levelName + "_" + choices[dialogChoice].targetNode.ToString() + "_CHOSEN", true, false);
        }
        onResume(choices[dialogChoice].targetNode);
    }

    // 0xce8248
    private void OnDialogChoice(int dialogChoice)
    {
        this.dialogChoice = dialogChoice;
    }
}
