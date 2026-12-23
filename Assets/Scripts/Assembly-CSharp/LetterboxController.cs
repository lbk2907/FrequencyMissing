using System.Collections;
using UnityEngine;

public class LetterboxController : MonoBehaviour
{
    public float suspensionChangeSpeed = 2f;
    public Animator letterboxingAnimator;
    private float letterboxingValue;
    private int letterboxingParameter = Animator.StringToHash("Letterboxing");

    // 0xcea5bc
    private void Awake()
    {
        InputManager.onUpdateSuspensionState += SetLetterboxing;
    }

    // 0xcea63c
    private void OnDestroy()
    {
        InputManager.onUpdateSuspensionState -= SetLetterboxing;
    }

    // 0xcea6bc
    private void SetLetterboxing(bool state)
    {
        StopCoroutine("SetLetterboxingRoutine");
        StartCoroutine("SetLetterboxingRoutine", state);
    }

    // 0xcea748, MoveNext 0xcea858: startValue never changes, so once it has begun the routine
    // runs until the next change of state stops it, as in the original
    private IEnumerator SetLetterboxingRoutine(bool state)
    {
        float startValue = letterboxingValue;
        float targetValue = state ? 1f : 0f;
        while (startValue != targetValue)
        {
            letterboxingValue = Mathf.MoveTowards(letterboxingValue, targetValue, suspensionChangeSpeed * Time.deltaTime);
            letterboxingAnimator.SetFloat(letterboxingParameter, letterboxingValue);
            yield return null;
        }
    }
}
