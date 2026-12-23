using System.Collections;
using UnityEngine;

public class EngineBossPuzzle : BaseBossPuzzle
{
    public int[] buttonSequence;
    public string finishedConditionID = "enginePuzzleDone";
    public AudioBase startAudio;
    public AudioBase[] hoverAudio;
    public string[] successInteractions;
    private int currentID = -1;
    private int numberOfFails;
    private bool isPlaying;

    // 0xcda444
    private void Awake()
    {
        InteractableEngineInteraction[] buttons = GetComponentsInChildren<InteractableEngineInteraction>(false);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].Initialize(this, i, hoverAudio[i]);
        }
    }

    // 0xcda500
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xcda520, MoveNext 0xcda620
    private IEnumerator PlayRoutine()
    {
        if (!isPlaying)
        {
            isPlaying = true;
            // the analytics methods are empty; which of them stood here is read from the texts prepared for them
            AnalyticsManager.Instance.LogEvent(LocationManager.instance.levelName + "_EngineBossPuzzle", true);
        }
        yield return startAudio.Play();
        int tempSuspended = InputManager.suspended;
        InputManager.suspended = 0;
        int sequenceNumber = 0;
        while (sequenceNumber < buttonSequence.Length)
        {
            currentID = -1;
            while (currentID < 0)
            {
                yield return null;
            }
            if (currentID != buttonSequence[sequenceNumber])
            {
                break;
            }
            InputManager.suspended++;
            yield return CodeNodeTargetManager.instance.Play((sequenceNumber + 1).ToString(), "BossPuzzle");
            yield return LocationManager.instance.PlayInteraction(successInteractions[sequenceNumber], "", false, "", true);
            InputManager.suspended--;
            sequenceNumber++;
        }
        if (sequenceNumber < buttonSequence.Length)
        {
            AnalyticsManager.Instance.LogEvent(LocationManager.instance.levelName + "_EngineBossPuzzleFailed-" + sequenceNumber.ToString());
            numberOfFails++;
        }
        else
        {
            LocationManager.instance.SetCondition(finishedConditionID, true);
            AnalyticsManager.Instance.StopTimedEvent(LocationManager.instance.levelName + "_EngineBossPuzzle", "Failed Attempts", numberOfFails.ToString());
            numberOfFails = 0;
        }
        InputManager.suspended = tempSuspended;
    }

    // 0xcda5b4
    public void SetFinished(int choice)
    {
        currentID = choice;
    }
}
