using System.Collections;
using UnityEngine;

public class CodeNodeStartAct : CodeNodeTarget
{
    public string[] audioIDs;
    public float hintWaitValue = 10f;
    public bool useTutorialMode;
    private bool isActive;
    private bool isPlaying;
    private float timer;
    private int audioID = -1;
    public static bool inputTouching;

    // 0xcdedf4
    private void Awake()
    {
        if (!useTutorialMode)
        {
            InputManager.onUpdateInputState += SetDragState;
        }
    }

    // 0xcdee78
    private void OnDestroy()
    {
        if (!useTutorialMode)
        {
            InputManager.onUpdateInputState -= SetDragState;
        }
    }

    // 0xcdeefc, MoveNext 0xcdf240
    private IEnumerator PlayAudio()
    {
        isPlaying = true;
        string clipID = PickAudioClip();
        AudioBase dialogAudio = AudioManager.instance.GetAudio(clipID);
        DialogManager.instance.SetSubtitle(clipID);
        yield return dialogAudio.Play();
        DialogManager.instance.SetSubtitle("");
        isPlaying = false;
    }

    // 0xcdef90
    public void Stop()
    {
        InputManager.instance.SetUnskippable(false);
        isActive = false;
        if (isPlaying)
        {
            InputManager.ForceSkipInput();
        }
    }

    // 0xcdf094
    private string PickAudioClip()
    {
        if (audioIDs.Length == 0)
        {
            return "";
        }
        audioID = (audioID + 1 >= audioIDs.Length) ? 0 : audioID + 1;
        return audioIDs[audioID];
    }

    // 0xcdf118
    public override Coroutine Play()
    {
        StartCoroutine(PlayRoutine());
        return null;
    }

    // 0xcdf140, MoveNext 0xcdf3d8
    private IEnumerator PlayRoutine()
    {
        isActive = true;
        inputTouching = false;
        InputManager.instance.SetUnskippable(true);
        while (isActive)
        {
            if (!isPlaying && !inputTouching)
            {
                timer += Time.deltaTime;
                if (timer > hintWaitValue)
                {
                    timer = 0f;
                    StartCoroutine(PlayAudio());
                }
            }
            yield return null;
        }
        InputManager.onUpdateInputState -= SetDragState;
    }

    // 0xcdf1d4
    private void SetDragState(bool pressed, Vector2 pos)
    {
        inputTouching = pressed;
    }
}
