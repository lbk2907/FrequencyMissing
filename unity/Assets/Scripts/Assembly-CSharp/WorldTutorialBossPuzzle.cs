using System.Collections;
using UnityEngine;

// PORT: Input.GetMouseButton(0) became PortInput.GetMouseButton(0) here, so that Space counts as the finger too
public class WorldTutorialBossPuzzle : BaseBossPuzzle
{
    public WorldTutorialInteractionAct[] tutorialInteractions;
    public WorldTutorialInteractionAct failInteraction;
    private bool isPlaying;
    private bool finishedSequence;
    private bool hoverState;
    private bool isPressed;

    // 0xcdce80
    private void Awake()
    {
        InputManager.onUpdateInputState += HandleonUpdateInputState;
    }

    // 0xcdd054
    private void OnDestroy()
    {
        InputManager.onUpdateInputState -= HandleonUpdateInputState;
    }

    // 0xcdd188
    private void HandleonUpdateInputState(bool pressed, Vector2 position)
    {
        isPressed = pressed;
    }

    // 0xcdd190
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcdd1b0, MoveNext 0xcdd9b4
    private IEnumerator PlayRoutine()
    {
        finishedSequence = false;
        int tempSuspended = InputManager.suspended;
        InputManager.suspended = 0;
        InputManager.instance.SetUnskippable(true);
        while (true)
        {
            if (!isPressed)
            {
                yield return StartCoroutine(SectionOne());
            }
            if (isPressed && !hoverState)
            {
                yield return StartCoroutine(SectionTwo());
            }
            if (isPressed && hoverState)
            {
                yield return StartCoroutine(SectionThree());
            }
            if (finishedSequence)
            {
                break;
            }
            if (!isPressed)
            {
                yield return StartCoroutine(SectionFail());
            }
            yield return null;
        }
        InputManager.instance.SetUnskippable(false);
        InputManager.suspended = tempSuspended;
    }

    // 0xcdd244, MoveNext 0xcdde34: until the screen is touched
    private IEnumerator SectionOne()
    {
        bool sectionDone = false;
        while (!sectionDone)
        {
            if (PortInput.GetMouseButton(0))
            {
                sectionDone = true;
            }
            else
            {
                StartCoroutine(PlayAudio(tutorialInteractions[0]));
            }
            while (isPlaying && !sectionDone)
            {
                if (PortInput.GetMouseButton(0))
                {
                    sectionDone = true;
                }
                yield return null;
            }
            if (sectionDone)
            {
                isPlaying = false;
            }
            yield return null;
        }
    }

    // 0xcdd2d8, MoveNext 0xcde138: until the finger finds the sound
    private IEnumerator SectionTwo()
    {
        bool sectionDone = false;
        while (!sectionDone && PortInput.GetMouseButton(0))
        {
            if (PortInput.GetMouseButton(0) && !hoverState)
            {
                StartCoroutine(PlayAudio(tutorialInteractions[1]));
            }
            while (isPlaying && !sectionDone && PortInput.GetMouseButton(0))
            {
                if (hoverState)
                {
                    sectionDone = true;
                }
                yield return null;
            }
            yield return null;
        }
        isPlaying = false;
        yield return null;
    }

    // 0xcdd36c, MoveNext 0xcddf98: until the finger is lifted on the sound
    private IEnumerator SectionThree()
    {
        while (PortInput.GetMouseButton(0) && hoverState && !finishedSequence)
        {
            if (PortInput.GetMouseButton(0) && hoverState)
            {
                StartCoroutine(PlayAudio(tutorialInteractions[2]));
            }
            while (isPlaying && hoverState && !finishedSequence)
            {
                yield return null;
            }
            yield return null;
            yield return null;
        }
        isPlaying = false;
        yield return null;
        yield return null;
    }

    // 0xcdd400, MoveNext 0xcddd1c
    private IEnumerator SectionFail()
    {
        if (!PortInput.GetMouseButton(0))
        {
            StartCoroutine(PlayAudio(failInteraction));
        }
        while (isPlaying)
        {
            if (PortInput.GetMouseButton(0))
            {
                isPlaying = false;
            }
            yield return null;
        }
        yield return null;
    }

    // 0xcdd494, MoveNext 0xcdd56c
    private IEnumerator PlayAudio(WorldTutorialInteractionAct act)
    {
        isPlaying = true;
        for (int i = 0; i < act.lines.Length; i++)
        {
            if (!isPlaying)
            {
                continue;
            }
            AudioBase dialogAudio = AudioManager.instance.GetAudio(act.lines[i]);
            DialogManager.instance.SetSubtitle(act.lines[i]);
            float length = dialogAudio.GetLength();
            float timer = 0f;
            dialogAudio.Play();
            while (isPlaying && timer < length)
            {
                timer += Time.deltaTime;
                yield return null;
            }
            DialogManager.instance.SetSubtitle("");
            if (!isPlaying)
            {
                dialogAudio.Stop();
                break;
            }
        }
        float delayTimer = 0f;
        while (isPlaying && delayTimer < act.loopDelay)
        {
            delayTimer += Time.deltaTime;
            yield return null;
        }
        isPlaying = false;
    }

    // 0xcdd54c
    public void SetHoverState(bool state)
    {
        hoverState = state;
    }

    // 0xcdd554
    public void SetFinished()
    {
        finishedSequence = true;
    }
}
