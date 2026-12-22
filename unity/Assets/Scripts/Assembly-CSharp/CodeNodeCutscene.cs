using System.Collections;
using UnityEngine;

public class CodeNodeCutscene : CodeNodeTarget
{
    public bool waitUntilFinished;
    public float waitUntilTime;
    public bool unskippable;
    private float length;
    private CutsceneBase[] cutsceneParts;

    // 0xcde4f8
    private void Start()
    {
        cutsceneParts = GetComponentsInChildren<CutsceneBase>();
        length = 0f;
        for (int i = 0; i < cutsceneParts.Length; i++)
        {
            cutsceneParts[i].Initialize();
            if (cutsceneParts[i].time + cutsceneParts[i].length > length)
            {
                length = cutsceneParts[i].time + cutsceneParts[i].length;
            }
        }
    }

    // 0xcde5e4
    public override Coroutine Play()
    {
        if (waitUntilFinished)
        {
            if (waitUntilTime > 0f)
            {
                StartCoroutine(PlayRoutine());
                return StartCoroutine(WaitRoutine());
            }
            return StartCoroutine(PlayRoutine());
        }
        StartCoroutine(PlayRoutine());
        return null;
    }

    // 0xcde664, MoveNext 0xcde798
    private IEnumerator PlayRoutine()
    {
        if (unskippable)
        {
            InputManager.instance.SetUnskippable(true);
        }
        yield return null;
        float currentTime = 0f;
        while (currentTime < length)
        {
            float lastTime = currentTime;
            currentTime += Time.deltaTime;
            for (int i = 0; i < cutsceneParts.Length; i++)
            {
                if (cutsceneParts[i].time < currentTime && cutsceneParts[i].time >= lastTime)
                {
                    cutsceneParts[i].Play();
                }
            }
            yield return null;
        }
        if (unskippable)
        {
            InputManager.instance.SetUnskippable(false);
        }
    }

    // 0xcde6d0, MoveNext 0xcde9cc
    public IEnumerator WaitRoutine()
    {
        yield return new WaitForSeconds(waitUntilTime);
    }
}
