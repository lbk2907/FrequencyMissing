using System.Collections;
using UnityEngine;

public class DialogTutorialHorizontalSubscriber : MonoBehaviour
{
    public float distanceThreshold = 1f;
    public DialogTutorialHorizontalAct act;
    private int currentIndex = -1;
    private float currentDistance;
    private float lastXPosition;
    private bool isActive;
    private bool isPlaying;

    // 0xcf1f38
    private void Awake()
    {
        DialogButton.onUpdateButtonID += UpdateIndex;
        InputManager.onUpdateInputState += UpdatePosition;
    }

    // 0xcf2010
    private void OnDestroy()
    {
        DialogButton.onUpdateButtonID -= UpdateIndex;
        InputManager.onUpdateInputState -= UpdatePosition;
    }

    // 0xcf20e8
    private void UpdateIndex(int index)
    {
        if (currentIndex == index)
        {
            return;
        }
        isPlaying = false;
        if (index < 0)
        {
            isActive = false;
            currentDistance = 0f;
            DialogManager.instance.SetSubtitle("");
        }
        currentIndex = index;
    }

    // 0xcf2180
    private void UpdatePosition(bool state, Vector2 pos)
    {
        if (currentIndex < 0 || !state)
        {
            return;
        }
        if (!isActive)
        {
            lastXPosition = pos.x;
            isActive = true;
        }
        currentDistance += Mathf.Abs(pos.x - lastXPosition) / Screen.height;
        if (currentDistance > distanceThreshold && !isPlaying)
        {
            currentDistance = 0f;
            StartCoroutine(PlayAudio(act));
        }
        lastXPosition = pos.x;
    }

    // 0xcf2228, MoveNext 0xcf22fc
    private IEnumerator PlayAudio(DialogTutorialHorizontalAct act)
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
            float length = dialogAudio != null ? dialogAudio.GetLength() : 0f;
            float timer = 0f;
            if (dialogAudio != null)
            {
                dialogAudio.Play();
            }
            while (isPlaying && timer < length)
            {
                timer += Time.deltaTime;
                yield return null;
            }
            DialogManager.instance.SetSubtitle("");
            if (!isPlaying)
            {
                if (dialogAudio != null)
                {
                    dialogAudio.Stop();
                }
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
}
