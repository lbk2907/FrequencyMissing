using System.Collections;
using UnityEngine;

public class TapeBossPuzzle : BaseBossPuzzle
{
    public Transform positionSprite;
    public float positionSensitivity = 2f;
    public Transform[] rotationSprites = new Transform[0];
    public float rotationSensitivity = 10f;
    public TapeBossSequence[] sequences;
    public float sequenceWaitTime = 0.25f;
    public float minValue = -2f;
    public float maxValue = 2f;
    public float targetThreshold = 0.1f;
    public AudioBase successAudio;
    public string successInteraction = "Success";
    public AudioBase deltaAudio;
    public float deltaAudioStrength = 10f;
    public float deltaAudioFalloffSpeed = 1f;
    public float deltaAudioMaxVolume = 0.3f;
    private float spriteWidth;

    // 0xcdbef8
    private void Awake()
    {
        spriteWidth = positionSprite.GetComponentInChildren<SpriteRenderer>().bounds.size.x;
    }

    // 0xcdbf70
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcdbf90, MoveNext 0xcdc788
    private IEnumerator PlayRoutine()
    {
        float xPos = 0f;
        float tickCounter = 0f;
        int tempSuspended = InputManager.suspended;
        InputManager.suspended = 0;
        // the analytics methods are empty; which of them stood here is read from the texts prepared for them
        AnalyticsManager.Instance.LogEvent(LocationManager.instance.levelName + "_TapeBossPuzzle", true);
        for (int i = 0; i < sequences.Length; i++)
        {
            for (int j = 0; j < sequences[i].instructions.Length; j++)
            {
                AudioClip clip = AudioManager.instance.GetClip(sequences[i].instructions[j].audioID);
                if (clip != null)
                {
                    sequences[i].instructions[j].targetAudioSource.clip = clip;
                }
                sequences[i].instructions[j].targetAudioSource.Play();
            }
            HandleAudio(xPos, i);
            float successCounter = 0f;
            while (successCounter < sequences[i].completionTime)
            {
                if (xPos > sequences[i].targetValue - targetThreshold && xPos < sequences[i].targetValue + targetThreshold)
                {
                    successCounter += Time.deltaTime;
                }
                else
                {
                    successCounter = 0f;
                }
                float delta = InputManager.instance.GetTouchDelta().x / Screen.height;
                for (int j = 0; j < rotationSprites.Length; j++)
                {
                    rotationSprites[j].Rotate(-Vector3.forward * delta * rotationSensitivity);
                }
                UpdatePosition(delta * positionSensitivity);
                xPos += delta;
                if (xPos < minValue)
                {
                    delta += minValue - xPos;
                    xPos = minValue;
                }
                if (xPos > maxValue)
                {
                    delta += maxValue - xPos;
                    xPos = maxValue;
                }
                HandleAudio(xPos, i);
                HandleTick(ref tickCounter, Mathf.Max(delta, 0f));
                HandleDeltaAudio(delta);
                yield return null;
            }
            for (int j = 0; j < sequences[i].instructions.Length; j++)
            {
                sequences[i].instructions[j].targetAudioSource.Stop();
            }
            StartCoroutine("FadeOutDeltaAudio");
            successAudio.Play();
            tickCounter = 0f;
            yield return new WaitForSeconds(sequenceWaitTime);
        }
        AnalyticsManager.Instance.StopTimedEvent(LocationManager.instance.levelName + "_TapeBossPuzzle");
        InputManager.suspended = tempSuspended;
        LocationManager.instance.PlayInteraction(successInteraction, "", false, "", true);
    }

    // 0xcdc024
    private void HandleTick(ref float tickCounter, float delta)
    {
        tickCounter += delta;
    }

    // 0xcdc034
    private void HandleAudio(float targetValue, int index)
    {
        for (int i = 0; i < sequences[index].instructions.Length; i++)
        {
            switch (sequences[index].instructions[i].targetVariable)
            {
                case TapeBossSequenceInstruction.TargetVariable.Pitch:
                    sequences[index].instructions[i].targetAudioSource.pitch = sequences[index].instructions[i].targetCurve.Evaluate(targetValue);
                    break;
                case TapeBossSequenceInstruction.TargetVariable.CutOff:
                    sequences[index].instructions[i].targetAudioSource.GetComponent<AudioLowPassFilter>().cutoffFrequency = sequences[index].instructions[i].targetCurve.Evaluate(targetValue);
                    break;
                case TapeBossSequenceInstruction.TargetVariable.DistWet:
                    sequences[index].instructions[i].targetAudioSource.GetComponent<AudioDistortionFilter>().distortionLevel = sequences[index].instructions[i].targetCurve.Evaluate(targetValue);
                    break;
                case TapeBossSequenceInstruction.TargetVariable.Volume:
                    sequences[index].instructions[i].targetAudioSource.volume = sequences[index].instructions[i].targetCurve.Evaluate(targetValue);
                    break;
            }
        }
    }

    // 0xcdc270, MoveNext 0xcdc660
    private IEnumerator FadeOutDeltaAudio()
    {
        while (deltaAudio.GetVolume() > 0f)
        {
            deltaAudio.SetVolume(Mathf.MoveTowards(deltaAudio.GetVolume(), 0f, deltaAudioMaxVolume * Time.deltaTime));
            yield return null;
        }
    }

    // 0xcdc304
    private void HandleDeltaAudio(float delta)
    {
        float strength = Mathf.Abs(delta) * deltaAudioStrength;
        float volume = Mathf.MoveTowards(deltaAudio.GetVolume() + strength, strength, deltaAudioFalloffSpeed * Time.deltaTime);
        deltaAudio.SetVolume(Mathf.Clamp(volume, 0f, deltaAudioMaxVolume));
    }

    // 0xcdc3ac
    private void UpdatePosition(float delta)
    {
        positionSprite.localPosition += Vector3.right * delta;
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
