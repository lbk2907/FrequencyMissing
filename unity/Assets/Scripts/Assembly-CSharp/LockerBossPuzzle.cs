using System.Collections;
using UnityEngine;

public class LockerBossPuzzle : BaseBossPuzzle
{
    public AudioSource puzzleAudioSource;
    public float perfectTimingValue = 1f;
    public float hitThreshold = 0.1f;
    public float attrition = 0.1f;
    public float targetValue = 10f;
    public float beatTimer = 2f;

    // 0xcdaeec
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcdaf0c, MoveNext 0xcdafc0: a hit counts by its distance to the nearest whole second
    private IEnumerator PlayRoutine()
    {
        float completionValue = 0f;
        double time = AudioSettings.dspTime;
        double nextEventTime = AudioSettings.dspTime + beatTimer;
        double startTime = time;
        bool canHit = true;
        while (completionValue < targetValue)
        {
            time = AudioSettings.dspTime;
            if (time + beatTimer * 0.5f > nextEventTime)
            {
                canHit = true;
                puzzleAudioSource.PlayScheduled(nextEventTime);
                nextEventTime += beatTimer;
            }
            // PORT: Input.GetMouseButtonDown(0), with Space as the finger too
            if (canHit && PortInput.GetMouseButtonDown(0))
            {
                canHit = false;
                float hitTime = (float)(time - startTime);
                float miss = Mathf.Clamp01(Mathf.Abs(hitTime - Mathf.Round(hitTime)) / hitThreshold);
                completionValue += Mathf.Lerp(perfectTimingValue, 0f, miss);
            }
            yield return null;
        }
    }
}
