using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioSimple : AudioBase
{
    // 0xcd9a38
    public override void Initialize()
    {
        volume = GetComponent<AudioSource>().volume;
    }

    // 0xcd9a9c
    public override Coroutine Play()
    {
        GetComponent<AudioSource>().Play();
        return null;
    }

    // 0xcd9afc
    public override Coroutine Stop()
    {
        GetComponent<AudioSource>().Stop();
        return null;
    }

    // 0xcd9b5c
    public override void SetVolume(float volume)
    {
        this.volume = volume;
        GetComponent<AudioSource>().volume = mixerGroupVolume * this.volume;
    }

    // 0xcd9bcc
    public override void SetMixerGroupVolume(float mixerGroupVolume)
    {
        this.mixerGroupVolume = mixerGroupVolume;
        GetComponent<AudioSource>().volume = this.mixerGroupVolume * volume;
    }

    // 0xcd9c3c
    public override float GetLength()
    {
        if (GetComponent<AudioSource>().clip != null)
        {
            return GetComponent<AudioSource>().clip.length;
        }
        return 0f;
    }
}
