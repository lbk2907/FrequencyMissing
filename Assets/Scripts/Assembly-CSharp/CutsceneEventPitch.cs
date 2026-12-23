using System.Collections;
using UnityEngine;

public class CutsceneEventPitch : CutsceneBase
{
    public enum AnimationMode
    {
        Curve = 0,
        Target = 1
    }

    public AudioBase audioBase;
    public string audioBaseString;
    public float animationTime;
    public AnimationMode mode = AnimationMode.Target;
    public AnimationCurve animationCurve = new AnimationCurve(new Keyframe(0f, 0f, -1f, 1f), new Keyframe(1f, 1f, 1f, -1f));
    public float pitchTarget;

    // 0xcdfab8
    public override void Initialize()
    {
        if (audioBase == null)
        {
            audioBase = AudioManager.instance.GetAudio(audioBaseString);
        }
        length = animationTime;
    }

    // 0xcdfb6c
    public override void Play()
    {
        if (mode == AnimationMode.Curve)
        {
            StartCoroutine(CurveRoutine());
        }
        if (mode == AnimationMode.Target)
        {
            StartCoroutine(TargetRoutine());
        }
    }

    // 0xcdfbc4, MoveNext 0xcdfe38
    private IEnumerator CurveRoutine()
    {
        float animationValue = 0f;
        while (animationValue < animationTime)
        {
            animationValue += Time.deltaTime;
            audioBase.SetPitch(animationCurve.Evaluate(animationValue));
            yield return null;
        }
    }

    // 0xcdfc30, MoveNext 0xcdff40
    private IEnumerator TargetRoutine()
    {
        float originalPitch = audioBase.GetPitch();
        float lerpValue = 0f;
        while (lerpValue < 1f)
        {
            lerpValue += Time.deltaTime / animationTime;
            audioBase.SetPitch(Mathf.Lerp(originalPitch, pitchTarget, animationCurve.Evaluate(lerpValue)));
            yield return null;
        }
    }
}
