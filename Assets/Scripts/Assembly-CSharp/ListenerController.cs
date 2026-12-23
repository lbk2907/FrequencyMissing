using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioLowPassFilter))]
public class ListenerController : MonoBehaviour
{
    public float touchMoveSpeed = 12f;
    public float releaseMoveSpeed = 4f;
    public float fadeTime = 0.25f;
    public float lowPassFilterFadeTime;
    public float lowPassInteractionDisabledCutoff;
    public AudioBase onInteractionEnabledAudio;
    public AudioBase onInteractionDisabledAudio;
    private AudioLowPassFilter lowPassFilter;
    private Transform ownTransform;
    private float fadeZPosition;
    private float zLerpValue;
    private float currentZPosition;
    private Vector2 currentPosition;
    private Vector2 targetPosition;
    private bool currentTouch;

    // 0xcea990
    private void Start()
    {
        lowPassFilter = GetComponent<AudioLowPassFilter>();
        ownTransform = transform;
        fadeZPosition = ownTransform.position.z;
        InputManager.onUpdateInputState += UpdatePosition;
        InputManager.onUpdateSuspensionState += SetLowpassFilter;
    }

    // 0xceaac8
    private void OnDestroy()
    {
        InputManager.onUpdateInputState -= UpdatePosition;
        InputManager.onUpdateSuspensionState -= SetLowpassFilter;
    }

    // 0xceaba0
    private void LateUpdate()
    {
        currentPosition = Vector2.Lerp(currentPosition, targetPosition, Time.deltaTime * (currentTouch ? touchMoveSpeed : releaseMoveSpeed));
        float direction = (currentTouch && !InputManager.isInDialog) ? 1f : -1f;
        zLerpValue = Mathf.Clamp01(zLerpValue + direction * Time.deltaTime / fadeTime);
        ownTransform.localPosition = new Vector3(currentPosition.x, currentPosition.y, Mathf.Lerp(fadeZPosition, 0f, zLerpValue));
    }

    // 0xceaccc
    private void UpdatePosition(bool touch, Vector2 position)
    {
        currentTouch = touch;
        if (touch && !InputManager.isInDialog)
        {
            targetPosition = ownTransform.parent.InverseTransformPoint(position);
        }
        else
        {
            targetPosition = Vector2.zero;
        }
    }

    // 0xcead9c
    public void SetLowpassFilter(bool state)
    {
        if (state)
        {
            onInteractionEnabledAudio.Play();
            StopCoroutine("LowPassFadeRoutine");
            StartCoroutine("LowPassFadeRoutine", lowPassInteractionDisabledCutoff);
        }
        else
        {
            onInteractionDisabledAudio.Play();
            StopCoroutine("LowPassFadeRoutine");
            StartCoroutine("LowPassFadeRoutine", 22000f);
        }
    }

    // 0xceae78, MoveNext 0xceaf3c
    private IEnumerator LowPassFadeRoutine(float targetFrequency)
    {
        float lerpValue = 0f;
        float originalFrequency = lowPassFilter.cutoffFrequency;
        while (lerpValue < 1f)
        {
            lerpValue += Time.deltaTime / lowPassFilterFadeTime;
            lowPassFilter.cutoffFrequency = Mathf.Lerp(originalFrequency, targetFrequency, lerpValue);
            yield return null;
        }
    }
}
