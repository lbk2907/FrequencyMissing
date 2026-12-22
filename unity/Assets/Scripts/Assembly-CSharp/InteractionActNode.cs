using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class InteractionActNode : InteractionFlowNode
{
    public ActLine[] lines;
    public int sequenceNr;

    // 0xce793c
    public void Initialize(int id, int nextNode, ActLine[] lines, int sequenceNr)
    {
        Initialize(id, nextNode);
        this.lines = lines;
        this.sequenceNr = sequenceNr;
    }

    // 0xce7970
    public override string GetNodeName()
    {
        return "InteractionActNode";
    }

    // 0xce79b0
    public override Coroutine Play(MonoBehaviour proxy, Action<int> onResume)
    {
        return proxy.StartCoroutine(PlayRoutine(onResume));
    }

    // 0xce79dc, MoveNext 0xce7a98
    private IEnumerator PlayRoutine(Action<int> onResume)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            AudioBase dialogAudio = AudioManager.instance.GetAudio(lines[i].audioID);
            LocationManager.instance.SetActiveNodeID(lines[i].id);
            if (dialogAudio != null && AudioManager.instance.GetAudio(lines[i].audioID).preDelay > 0f)
            {
                DialogManager.instance.SetSubtitle("");
                yield return new WaitForSeconds(AudioManager.instance.GetAudio(lines[i].audioID).preDelay);
            }
            DialogManager.instance.SetSubtitle(lines[i].audioID);
            yield return AudioManager.instance.Play(lines[i].audioID);
            if (dialogAudio != null && AudioManager.instance.GetAudio(lines[i].audioID).postDelay > 0f)
            {
                DialogManager.instance.SetSubtitle("");
                yield return new WaitForSeconds(AudioManager.instance.GetAudio(lines[i].audioID).postDelay);
            }
        }
        DialogManager.instance.SetSubtitle("");
        onResume(nextNode);
    }
}
