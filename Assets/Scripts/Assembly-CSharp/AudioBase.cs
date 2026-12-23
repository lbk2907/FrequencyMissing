using UnityEngine;

public class AudioBase : MonoBehaviour
{
    public bool playAutomatically;
    public float preDelay;
    public float postDelay;
    protected float volume = 1f;
    protected float mixerGroupVolume;

    // 0xce1d88
    private void Awake()
    {
        Initialize();
    }

    // 0xcd9a98
    public virtual void Initialize()
    {
    }

    // 0xce1d94
    public virtual Coroutine Play()
    {
        return null;
    }

    // 0xce1d9c
    public virtual Coroutine Stop()
    {
        return null;
    }

    // 0xce1da4
    public virtual void SetVolume(float volume)
    {
        this.volume = volume;
    }

    // 0xce1dac
    public virtual float GetVolume()
    {
        return volume;
    }

    // 0xce1db4
    public virtual void SetMixerGroupVolume(float mixerGroupVolume)
    {
        this.mixerGroupVolume = mixerGroupVolume;
    }

    // 0xce1dbc
    public virtual void SetPitch(float pitch)
    {
    }

    // 0xce1dc0
    public virtual float GetPitch()
    {
        return 1f;
    }

    // 0xce1dc8
    public virtual float GetLength()
    {
        return 0f;
    }

    // 0xce1dd0
    public virtual string GetID()
    {
        return gameObject.name;
    }

    // 0xce1df0
    public virtual AudioClip GetClip()
    {
        return null;
    }

    // 0xce1df8
    public virtual bool IsPlaying()
    {
        return false;
    }
}
