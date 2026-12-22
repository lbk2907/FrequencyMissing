using System.Collections;
using UnityEngine;

public class CodeNodeStopAct : CodeNodeTarget
{
    public CodeNodeStartAct[] targetNodes;

    // 0xcdf5d8
    public override Coroutine Play()
    {
        foreach (CodeNodeStartAct targetNode in targetNodes)
        {
            targetNode.Stop();
        }
        return StartCoroutine(Wait());
    }

    // 0xcdf650, MoveNext 0xcdf6dc
    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.1f);
    }
}
