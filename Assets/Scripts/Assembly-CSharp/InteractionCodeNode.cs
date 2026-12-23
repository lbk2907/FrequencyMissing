using System;
using UnityEngine;

[Serializable]
public class InteractionCodeNode : InteractionFlowNode
{
    public string target;
    public string function;

    // 0xce7fd8
    public void Initialize(int id, int nextNode, string target, string function)
    {
        Initialize(id, nextNode);
        this.target = target;
        this.function = function;
    }

    // 0xce8010
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        onResume(nextNode);
        return CodeNodeTargetManager.instance.Play(target, function);
    }

    // 0xce8084
    public override string GetNodeName()
    {
        return "InteractionCodeNode";
    }
}
