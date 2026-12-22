using System.Collections;
using UnityEngine;

public class AudioDialogButton : AudioBase
{
    public string overrideID;
    public bool appendixNode;

    // 0xce1e00
    public override Coroutine Play()
    {
        return StartCoroutine("PlayRoutine");
    }

    // 0xce1e4c, MoveNext 0xce21c8
    private IEnumerator PlayRoutine()
    {
        LocationManager manager = LocationManager.instance;
        string path;
        if (!string.IsNullOrEmpty(overrideID))
        {
            path = manager.language + "/" + overrideID;
        }
        else if (appendixNode)
        {
            path = manager.language + "/" + manager.levelName + "/" + gameObject.name;
        }
        else
        {
            path = manager.language + "/" + manager.levelName + "/" + manager.GetCurrentLocationName() + "/" + gameObject.name;
        }
        AudioClip clip = (AudioClip)Resources.Load(path);
        AudioManager.instance.dialogAudio.clip = clip;
        AudioManager.instance.dialogAudio.Play();
        yield return new WaitForSeconds(clip != null ? clip.length : 1f);
    }

    // 0xce1ee0
    public override Coroutine Stop()
    {
        StopCoroutine("PlayRoutine");
        AudioManager.instance.dialogAudio.Stop();
        return null;
    }

    // 0xce1f74: the original's path has no language in front, unlike PlayRoutine's
    public override float GetLength()
    {
        LocationManager manager = LocationManager.instance;
        AudioClip clip = (AudioClip)Resources.Load(manager.levelName + "/" + manager.GetCurrentLocationName() + "/" + gameObject.name);
        if (clip != null)
        {
            return clip.length;
        }
        return 1f;
    }

    // 0xce2170
    public override string GetID()
    {
        if (string.IsNullOrEmpty(overrideID))
        {
            return gameObject.name;
        }
        return overrideID;
    }
}
