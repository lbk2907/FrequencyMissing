using System;
using UnityEngine;

[Serializable]
public class InteractionTransitionNode : InteractionFlowNode
{
    public string targetLocation;

    // 0xce8d0c
    public void Initialize(int id, int nextNode, string targetLocation)
    {
        Initialize(id, nextNode);
        this.targetLocation = targetLocation;
    }

    // 0xce8d20
    public override string GetNodeName()
    {
        return "InteractionTransitionNode";
    }

    // 0xce8d60
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        onResume(nextNode);
        return LocationManager.instance.ChangeLocation(targetLocation);
    }
}
