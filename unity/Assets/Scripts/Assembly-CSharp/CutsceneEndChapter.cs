using System.Collections;
using UnityEngine;

public class CutsceneEndChapter : CutsceneBase
{
    // 0xcdf854
    private void Awake()
    {
        length = 1f;
    }

    // 0xcdf860
    public override void Play()
    {
        StartCoroutine(PlayRoutine());
    }

    // 0xcdf880, MoveNext 0xcdf90c
    private IEnumerator PlayRoutine()
    {
        SaveManager.SetBool(LocationManager.instance.levelName + "_COMPLETED", true, true);
        yield return LocationManager.instance.ChangeLocation("");
        Application.LoadLevel(0);
    }
}
