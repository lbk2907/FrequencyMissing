using UnityEngine;

public class PlayBossPuzzle : CodeNodeTarget
{
    public BaseBossPuzzle bossPuzzle;

    // 0xce0ea4
    public override Coroutine Play()
    {
        return bossPuzzle.Play();
    }
}
