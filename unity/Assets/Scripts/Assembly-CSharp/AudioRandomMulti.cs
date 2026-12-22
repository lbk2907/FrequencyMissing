using System.Collections;
using UnityEngine;

public class AudioRandomMulti : AudioBase
{
    public bool exclusive;
    public bool loop;
    public AudioSource[] audioSources;
    private int lastID = -1;
    private bool isPlaying;

    // 0xcd8a84
    public override void Initialize()
    {
        if (audioSources.Length != 0)
        {
            volume = audioSources[0].volume;
        }
    }

    // 0xcd8ac4
    private void OnEnable()
    {
        isPlaying = false;
        if (playAutomatically)
        {
            Play();
        }
    }

    // 0xcd8ae0
    public override Coroutine Play()
    {
        if (audioSources.Length != 0 && enabled && !(exclusive && isPlaying))
        {
            return StartCoroutine("PlayRoutine");
        }
        return null;
    }

    // 0xcd8b70, MoveNext 0xcd9108
    private IEnumerator PlayRoutine()
    {
        isPlaying = true;
        int audioIndex = PickAudioClip();
        yield return new WaitForSeconds(preDelay);
        if (audioIndex >= 0)
        {
            audioSources[audioIndex].Play();
            while (audioSources[audioIndex].isPlaying)
            {
                yield return null;
            }
        }
        yield return new WaitForSeconds(postDelay);
        isPlaying = false;
        if (loop)
        {
            Play();
        }
    }

    // 0xcd8c04
    private int PickAudioClip()
    {
        if (audioSources.Length == 0)
        {
            return -1;
        }
        int id;
        if (audioSources.Length == 1)
        {
            id = 0;
        }
        else
        {
            // a source that is free and was not the last one used, when there is one
            bool oneIsFree = false;
            for (int i = 0; i < audioSources.Length; i++)
            {
                if (i != lastID && !audioSources[i].isPlaying)
                {
                    oneIsFree = true;
                    break;
                }
            }
            if (oneIsFree)
            {
                do
                {
                    id = Random.Range(0, audioSources.Length);
                }
                while (id == lastID || audioSources[id].isPlaying);
            }
            else
            {
                do
                {
                    id = Random.Range(0, audioSources.Length);
                }
                while (id == lastID);
            }
        }
        lastID = id;
        return id;
    }

    // 0xcd8d38
    public override Coroutine Stop()
    {
        StopCoroutine("PlayRoutine");
        isPlaying = false;
        for (int i = 0; i < audioSources.Length; i++)
        {
            audioSources[i].Stop();
        }
        return null;
    }

    // 0xcd8dd8
    public override void SetVolume(float volume)
    {
        this.volume = volume;
        for (int i = 0; i < audioSources.Length; i++)
        {
            audioSources[i].volume = mixerGroupVolume * this.volume;
        }
    }

    // 0xcd8e44
    public override void SetMixerGroupVolume(float mixerGroupVolume)
    {
        this.mixerGroupVolume = mixerGroupVolume;
        for (int i = 0; i < audioSources.Length; i++)
        {
            audioSources[i].volume = this.mixerGroupVolume * volume;
        }
    }

    // 0xcd8eb0
    public override void SetPitch(float pitch)
    {
        for (int i = 0; i < audioSources.Length; i++)
        {
            audioSources[i].pitch = pitch;
        }
    }

    // 0xcd8f20: the original asks for a source on its own object, not one of audioSources
    public override float GetPitch()
    {
        return GetComponent<AudioSource>().pitch;
    }

    // 0xcd8f78
    public override float GetLength()
    {
        float length = 0f;
        for (int i = 0; i < audioSources.Length; i++)
        {
            if (audioSources[i].clip.length / audioSources[i].pitch > length)
            {
                length = audioSources[i].clip.length / audioSources[i].pitch;
            }
        }
        return length;
    }

    // 0xcd9094: the original asks for a source on its own object, not one of audioSources
    public override bool IsPlaying()
    {
        return GetComponent<AudioSource>().isPlaying;
    }
}
