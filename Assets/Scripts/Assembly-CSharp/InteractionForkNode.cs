using System;
using UnityEngine;

[Serializable]
public class InteractionForkNode : InteractionFlowNode
{
    public int firstTimeTargetNode;

    // 0xce8610
    public void Initialize(int id, int nextNode, int firstTimeTargetNode)
    {
        Initialize(id, nextNode);
        this.firstTimeTargetNode = firstTimeTargetNode;
    }

    // 0xce861c
    public override string GetNodeName()
    {
        return "InteractionForkNode";
    }

    // 0xce865c
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        int target = nextNode;
        if (!LocationManager.instance.GetCondition(id.ToString()))
        {
            LocationManager.instance.SetCondition(id.ToString(), true);
            target = firstTimeTargetNode;
        }
        onResume(target);
        return null;
    }
}
