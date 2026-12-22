using UnityEngine;

public class CodeNodeEndChapter : CodeNodeTarget
{
    // 0xcdeac4
    public override Coroutine Play()
    {
        return LocationManager.instance.EndChapter();
    }
}
