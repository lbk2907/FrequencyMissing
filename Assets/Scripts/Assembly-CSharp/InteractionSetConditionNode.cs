using System;
using UnityEngine;

[Serializable]
public class InteractionSetConditionNode : InteractionFlowNode
{
    public string condition;
    public bool state;

    // 0xce8a3c
    public void Initialize(int id, int nextNode, string condition, bool state)
    {
        Initialize(id, nextNode);
        this.condition = condition;
        this.state = state;
    }

    // 0xce8a70
    public override string GetNodeName()
    {
        return "InteractionSetConditionNode";
    }

    // 0xce8ab0
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        AnalyticsManager.Instance.LogCritPath(LocationManager.instance.levelName + "_" + condition + "-" + state.ToString());
        LocationManager.instance.SetCondition(condition, state);
        onResume(nextNode);
        LocationManager.instance.UpdateInteractions();
        return null;
    }
}
