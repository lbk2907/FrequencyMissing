using System.Collections;
using UnityEngine;

public class CodeNodeContinueGame : CodeNodeTarget
{
    public SaveManager saveManager;

    // 0xcde2c8
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcde2e8, MoveNext 0xcde390
    private IEnumerator PlayRoutine()
    {
        LocationManager.instance.SetTransitionAudio("");
        MusicManager.Instance.SetMusicSettings("ChapterEnd");
        yield return LocationManager.instance.ChangeLocation("");
        saveManager.Continue();
    }
}
