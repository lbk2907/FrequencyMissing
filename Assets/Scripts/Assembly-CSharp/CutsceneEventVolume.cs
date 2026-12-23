using System.Collections;
using UnityEngine;

public class CutsceneEventVolume : CutsceneBase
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
    public float volumeTarget;

    // 0xce00a0
    public override void Initialize()
    {
        if (audioBase == null)
        {
            audioBase = AudioManager.instance.GetAudio(audioBaseString);
        }
        length = animationTime;
    }

    // 0xce0154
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

    // 0xce01ac, MoveNext 0xce0420
    private IEnumerator CurveRoutine()
    {
        float animationValue = 0f;
        while (animationValue < animationTime)
        {
            animationValue += Time.deltaTime;
            audioBase.SetVolume(animationCurve.Evaluate(animationValue));
            yield return null;
        }
    }

    // 0xce0218, MoveNext 0xce0528
    private IEnumerator TargetRoutine()
    {
        float originalVolume = audioBase.GetVolume();
        float lerpValue = 0f;
        while (lerpValue < 1f)
        {
            lerpValue += Time.deltaTime / animationTime;
            audioBase.SetVolume(Mathf.Lerp(originalVolume, volumeTarget, animationCurve.Evaluate(lerpValue)));
            yield return null;
        }
    }
}
