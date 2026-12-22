using System.Collections;
using UnityEngine;

public class CodeNodeNewGame : CodeNodeTarget
{
    public SaveManager saveManager;

    // 0xcdeb20
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcdeb40, MoveNext 0xcdebe0
    private IEnumerator PlayRoutine()
    {
        LocationManager.instance.SetTransitionAudio("");
        MusicManager.Instance.SetMusicSettings("ChapterEnd");
        yield return LocationManager.instance.ChangeLocation("");
        saveManager.NewGame();
    }
}
