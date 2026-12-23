using System.Collections;
using UnityEngine;

public class AudioActLine : AudioBase
{
    public string locationOverride;
    public string overrideID;
    public bool appendixNode;
    private AudioClip preloadedClip;

    // 0xce1190, MoveNext 0xce1c2c
    private IEnumerator Start()
    {
        while (LocationManager.instance == null)
        {
            yield return null;
        }
        if (AudioManager.instance.preloadActLines)
        {
            preloadedClip = GetClip();
        }
    }

    // 0xce1224
    public override Coroutine Play()
    {
        return StartCoroutine(PlayRoutine());
    }

    // 0xce1244, MoveNext 0xce1814
    private IEnumerator PlayRoutine()
    {
        float clipLength = 1f;
        bool actlineUnseen = !IsUsed();
        if (AudioManager.instance.preloadActLines)
        {
            if (preloadedClip != null)
            {
                AudioManager.instance.dialogAudio.clip = preloadedClip;
                clipLength = preloadedClip.length;
            }
        }
        else
        {
            AudioClip clip = GetClip();
            if (clip != null)
            {
                AudioManager.instance.dialogAudio.clip = clip;
                clipLength = clip.length;
            }
        }
        float time = 0f;
        bool hasPlayed = false;
        while (time < clipLength)
        {
            time += Time.deltaTime;
            if (!hasPlayed)
            {
                hasPlayed = true;
                AudioManager.instance.dialogAudio.Play();
            }
            if (InputManager.GetSkipInput(actlineUnseen))
            {
                AudioManager.instance.dialogAudio.Stop();
                break;
            }
            yield return null;
        }
        SetUsed();
        yield return null;
    }

    // 0xce12d8
    public override Coroutine Stop()
    {
        AudioManager.instance.dialogAudio.Stop();
        return null;
    }

    // 0xce133c
    public override float GetLength()
    {
        AudioClip clip = GetClip();
        if (clip != null)
        {
            return clip.length;
        }
        return 1f;
    }

    // 0xce13dc
    public override AudioClip GetClip()
    {
        return (AudioClip)Resources.Load(GetClipPath());
    }

    // 0xce1444
    public string GetClipPath()
    {
        LocationManager manager = LocationManager.instance;
        if (!string.IsNullOrEmpty(overrideID))
        {
            return manager.language + "/" + overrideID;
        }
        if (appendixNode)
        {
            return manager.language + "/" + manager.levelName + "/" + gameObject.name;
        }
        return manager.language + "/" + manager.levelName + "/" + transform.parent.name + "/" + gameObject.name;
    }

    // PORT: PlayerPrefs became PortSaves here and in IsUsed (see SaveManager)
    // 0xce173c
    public void SetUsed()
    {
        PortSaves.SetInt(GetClipPath() + "_AUDIO_USED", 1);
    }

    // 0xce1798
    public bool IsUsed()
    {
        return PortSaves.GetInt(GetClipPath() + "_AUDIO_USED", 0) == 1;
    }
}
