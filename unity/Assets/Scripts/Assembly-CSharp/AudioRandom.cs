using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioRandom : AudioBase
{
    public bool exclusive;
    public bool loop;
    public AudioClip[] clips;
    private int lastID = -1;
    private bool isPlaying;

    // 0xcd8260
    public override void Initialize()
    {
        volume = GetComponent<AudioSource>().volume;
    }

    // 0xcd82c0
    private void OnEnable()
    {
        isPlaying = false;
        if (playAutomatically)
        {
            Play();
        }
    }

    // 0xcd82dc
    public override Coroutine Play()
    {
        if (clips.Length != 0 && enabled && !(exclusive && isPlaying))
        {
            return StartCoroutine("PlayRoutine");
        }
        return null;
    }

    // 0xcd836c, MoveNext 0xcd8844
    private IEnumerator PlayRoutine()
    {
        isPlaying = true;
        GetComponent<AudioSource>().clip = PickAudioClip();
        yield return new WaitForSeconds(preDelay);
        GetComponent<AudioSource>().Play();
        while (GetComponent<AudioSource>().isPlaying)
        {
            yield return null;
        }
        yield return new WaitForSeconds(postDelay);
        isPlaying = false;
        if (loop)
        {
            Play();
        }
    }

    // 0xcd8400
    private AudioClip PickAudioClip()
    {
        if (clips.Length == 0)
        {
            return null;
        }
        if (clips.Length < 2)
        {
            return clips[0];
        }
        int id;
        do
        {
            id = Random.Range(0, clips.Length);
        }
        while (id == lastID);
        lastID = id;
        return clips[id];
    }

    // 0xcd848c
    public override Coroutine Stop()
    {
        StopCoroutine("PlayRoutine");
        isPlaying = false;
        GetComponent<AudioSource>().Stop();
        return null;
    }

    // 0xcd851c
    public override void SetVolume(float volume)
    {
        this.volume = volume;
        GetComponent<AudioSource>().volume = mixerGroupVolume * this.volume;
    }

    // 0xcd858c
    public override void SetMixerGroupVolume(float mixerGroupVolume)
    {
        this.mixerGroupVolume = mixerGroupVolume;
        GetComponent<AudioSource>().volume = this.mixerGroupVolume * volume;
    }

    // 0xcd85fc
    public override void SetPitch(float pitch)
    {
        GetComponent<AudioSource>().pitch = pitch;
    }

    // 0xcd8664
    public override float GetPitch()
    {
        return GetComponent<AudioSource>().pitch;
    }

    // 0xcd86bc
    public override float GetLength()
    {
        float length = 0f;
        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i].length / GetComponent<AudioSource>().pitch > length)
            {
                length = clips[i].length / GetComponent<AudioSource>().pitch;
            }
        }
        return length;
    }

    // 0xcd87d0
    public override bool IsPlaying()
    {
        return GetComponent<AudioSource>().isPlaying;
    }
}
