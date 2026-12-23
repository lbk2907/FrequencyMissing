using System.Collections;
using UnityEngine;

public class SafeBossPuzzle : BaseBossPuzzle
{
    public Transform rotationSprite;
    public float rotationSensitivity = 10f;
    public Transform positionSprite;
    public float positionSensitivity = 200f;
    public float[] targetPosition;
    public float failThreshold;
    public float tickThreshold = 5f;
    public float sequenceWaitTime = 0.25f;
    public AudioBase clickLeftAudio;
    public AudioBase clickRightAudio;
    public AudioBase successAudio;
    public AudioBase failAudio;
    public string[] failInteractions;
    public string successInteraction = "Success";
    public float failAudioDelay = 2f;
    private float spriteWidth;
    private int failID = -1;

    // 0xcdb200
    private void Awake()
    {
        spriteWidth = positionSprite.GetComponentInChildren<SpriteRenderer>().bounds.size.x;
    }

    // 0xcdb278
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcdb298, MoveNext 0xcdb68c
    private IEnumerator PlayRoutine()
    {
        int numberOfFails = 0;
        float xPos = 0f;
        float tickCounter = 0f;
        int tempSuspended = InputManager.suspended;
        InputManager.suspended = 0;
        // the analytics methods are empty; which of them stood here is read from the texts prepared for them
        AnalyticsManager.Instance.LogEvent(LocationManager.instance.levelName + "_SafeBossPuzzle", true);
        for (int i = 0; i < targetPosition.Length; i++)
        {
            float failCounter = 0f;
            if (xPos < targetPosition[i])
            {
                while (xPos < targetPosition[i] && failCounter > -failThreshold)
                {
                    float delta = InputManager.instance.GetTouchDelta().x / Screen.height;
                    rotationSprite.Rotate(-Vector3.forward * delta * rotationSensitivity);
                    UpdatePosition(delta * positionSensitivity);
                    xPos += delta;
                    failCounter = Mathf.Min(failCounter + delta, 0f);
                    if (HandleTick(ref tickCounter, Mathf.Max(delta, 0f)))
                    {
                        clickRightAudio.Play();
                    }
                    yield return null;
                }
            }
            else
            {
                while (xPos > targetPosition[i] && failCounter < failThreshold)
                {
                    float delta = InputManager.instance.GetTouchDelta().x / Screen.height;
                    rotationSprite.Rotate(-Vector3.forward * delta * rotationSensitivity);
                    UpdatePosition(delta * positionSensitivity);
                    xPos += delta;
                    failCounter = Mathf.Max(failCounter + delta, 0f);
                    if (HandleTick(ref tickCounter, Mathf.Min(delta, 0f)))
                    {
                        clickLeftAudio.Play();
                    }
                    yield return null;
                }
            }
            if (Mathf.Abs(failCounter) >= failThreshold)
            {
                AnalyticsManager.Instance.LogEvent(LocationManager.instance.levelName + "_SafeBossPuzzleFailed-" + i.ToString());
                i = -1;
                xPos = 0f;
                rotationSprite.rotation = Quaternion.identity;
                positionSprite.localPosition = new Vector3(0f, positionSprite.localPosition.y, positionSprite.localPosition.z);
                InputManager.suspended++;
                failAudio.Play();
                yield return new WaitForSeconds(failAudioDelay);
                yield return LocationManager.instance.PlayInteraction(PickFailInteraction(), "", false, "", true);
                InputManager.suspended--;
            }
            else
            {
                successAudio.Play();
            }
            tickCounter = 0f;
            yield return new WaitForSeconds(sequenceWaitTime);
        }
        // numberOfFails is never counted up in the original
        AnalyticsManager.Instance.StopTimedEvent(LocationManager.instance.levelName + "_SafeBossPuzzle", "Failed Attempts", numberOfFails.ToString());
        InputManager.suspended = tempSuspended;
        LocationManager.instance.PlayInteraction(successInteraction, "", false, "", true);
    }

    // 0xcdb32c
    private void UpdatePosition(float delta)
    {
        positionSprite.localPosition += Vector3.right * delta;
        while (positionSprite.localPosition.x > spriteWidth || positionSprite.localPosition.x < -spriteWidth)
        {
            if (positionSprite.localPosition.x > spriteWidth)
            {
                positionSprite.localPosition -= Vector3.right * spriteWidth;
            }
            if (positionSprite.localPosition.x < -spriteWidth)
            {
                positionSprite.localPosition += Vector3.right * spriteWidth;
            }
        }
    }

    // 0xcdb53c
    private bool HandleTick(ref float tickCounter, float delta)
    {
        tickCounter += delta;
        if (tickCounter >= tickThreshold)
        {
            tickCounter -= tickThreshold;
            return true;
        }
        if (tickCounter <= -tickThreshold)
        {
            tickCounter += tickThreshold;
            return true;
        }
        return false;
    }

    // 0xcdb580
    private string PickFailInteraction()
    {
        if (failInteractions.Length == 0)
        {
            return "";
        }
        failID = failID + 1 >= failInteractions.Length ? 0 : failID + 1;
        return failInteractions[failID];
    }
}
