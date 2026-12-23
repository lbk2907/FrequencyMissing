using System.Collections;
using UnityEngine;

public class CutsceneShakeTransform : CutsceneBase
{
    public Transform targetTransform;
    public float animationTime = 0.5f;
    public AnimationCurve animationCurve;

    // 0xce09cc
    public override void Initialize()
    {
        length = animationTime;
    }

    // 0xce09d8
    public override void Play()
    {
        StartCoroutine(CurveRoutine());
    }

    // 0xce09f8, MoveNext 0xce0aa0
    private IEnumerator CurveRoutine()
    {
        float animationValue = 0f;
        Vector3 position = targetTransform.localPosition;
        while (animationValue < animationTime)
        {
            animationValue += Time.deltaTime;
            targetTransform.localPosition = position + Vector3.right * animationCurve.Evaluate(animationValue);
            yield return null;
        }
        targetTransform.localPosition = position + Vector3.right * animationCurve.Evaluate(animationValue);
    }
}
