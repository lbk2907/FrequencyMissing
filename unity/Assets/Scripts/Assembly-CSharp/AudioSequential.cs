using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioSequential : AudioBase
{
    public bool beginRandom;
    public bool loop;
    public AudioClip[] clips;
    private float length;
    private int audioID = -1;

    // 0xcd9334
    public override void Initialize()
    {
        volume = GetComponent<AudioSource>().volume;
        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i].length > length)
            {
                length = clips[i].length;
            }
        }
        length = length + preDelay + postDelay;
        if (beginRandom)
        {
            audioID = Random.Range(0, clips.Length);
        }
    }

    // 0xcd9440
    private void OnEnable()
    {
        if (playAutomatically)
        {
            Play();
        }
    }

    // 0xcd9458
    public override Coroutine Play()
    {
        if (clips.Length != 0 && enabled)
        {
            return StartCoroutine("PlayRoutine");
        }
        return null;
    }

    // 0xcd94d8, MoveNext 0xcd980c
    private IEnumerator PlayRoutine()
    {
        GetComponent<AudioSource>().clip = PickAudioClip();
        yield return new WaitForSeconds(preDelay);
        GetComponent<AudioSource>().Play();
        while (GetComponent<AudioSource>().isPlaying)
        {
            yield return null;
        }
        yield return new WaitForSeconds(postDelay);
        if (loop)
        {
            Play();
        }
    }

    // 0xcd956c
    private AudioClip PickAudioClip()
    {
        if (clips.Length == 0)
        {
            return null;
        }
        audioID = (audioID + 1 >= clips.Length) ? 0 : audioID + 1;
        return clips[audioID];
    }

    // 0xcd95bc
    public override Coroutine Stop()
    {
        StopCoroutine("PlayRoutine");
        GetComponent<AudioSource>().Stop();
        return null;
    }

    // 0xcd9648
    public override void SetVolume(float volume)
    {
        this.volume = volume;
        GetComponent<AudioSource>().volume = mixerGroupVolume * this.volume;
    }

    // 0xcd96b8
    public override void SetMixerGroupVolume(float mixerGroupVolume)
    {
        this.mixerGroupVolume = mixerGroupVolume;
        GetComponent<AudioSource>().volume = this.mixerGroupVolume * volume;
    }

    // 0xcd9728
    public override void SetPitch(float pitch)
    {
        GetComponent<AudioSource>().pitch = pitch;
    }

    // 0xcd9790
    public override float GetPitch()
    {
        return GetComponent<AudioSource>().pitch;
    }

    // 0xcd97e8
    public override float GetLength()
    {
        return length;
    }
}
