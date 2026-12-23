using UnityEngine;

public class CodeNodeStopAudio : CodeNodeTarget
{
    public AudioBase audioBase;

    // 0xcdf7c0
    public override Coroutine Play()
    {
        audioBase.Stop();
        return null;
    }
}
