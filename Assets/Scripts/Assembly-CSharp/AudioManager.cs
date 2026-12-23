using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private class AudioMixerGroup
    {
        private AudioBase[] audioBases;
        private float mixerGroupVolume;

        // 0xce2934
        public AudioMixerGroup(AudioBase[] audioBases, float startVolume = 0f)
        {
            this.audioBases = audioBases;
            mixerGroupVolume = startVolume;
            SetMixerGroupVolume(startVolume);
        }

        // 0xce2ef8
        public void SetMixerGroupVolume(float volume)
        {
            for (int i = 0; i < audioBases.Length; i++)
            {
                audioBases[i].SetMixerGroupVolume(volume);
            }
            mixerGroupVolume = volume;
        }

        // 0xce2f70
        public float GetMixerGroupVolume()
        {
            return mixerGroupVolume;
        }
    }

    public bool preloadActLines;
    public Transform dialogRoot;
    public AudioSource dialogAudio;
    public GameObject[] mixerGroupRoots;
    private Dictionary<string, AudioBase> audioDictionary = new Dictionary<string, AudioBase>();
    private Dictionary<string, AudioMixerGroup> audioMixerGroupDictionary = new Dictionary<string, AudioMixerGroup>();
    public static AudioManager instance;

    // 0xce2670
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        foreach (AudioBase audioBase in GetComponentsInChildren<AudioBase>())
        {
            audioDictionary.Add(audioBase.gameObject.name, audioBase);
        }
    }

    // 0xce280c
    private void Start()
    {
        foreach (GameObject root in mixerGroupRoots)
        {
            AudioBase[] audioBases = root.GetComponentsInChildren<AudioBase>(true);
            audioMixerGroupDictionary.Add(root.name, new AudioMixerGroup(audioBases, 0f));
        }
    }

    // 0xce2980
    private void OnDestroy()
    {
        if (instance != this)
        {
            return;
        }
        instance = null;
    }

    // 0xce2a34
    public Coroutine Play(string audioID)
    {
        if (audioDictionary.ContainsKey(audioID))
        {
            return audioDictionary[audioID].Play();
        }
        Debug.LogWarning(audioID + " is missing from audio dictionary!");
        return null;
    }

    // 0xce2b34
    public Coroutine Stop(string audioID)
    {
        if (audioDictionary.ContainsKey(audioID))
        {
            return audioDictionary[audioID].Stop();
        }
        Debug.LogWarning(audioID + " is missing from audio dictionary!");
        return null;
    }

    // 0xce2c34
    public bool ContainsAudio(string audioID)
    {
        if (string.IsNullOrEmpty(audioID))
        {
            return false;
        }
        return audioDictionary.ContainsKey(audioID);
    }

    // 0xcdd7f8
    public AudioBase GetAudio(string audioID)
    {
        if (ContainsAudio(audioID))
        {
            return audioDictionary[audioID];
        }
        return null;
    }

    // 0xce2cac
    public string GetID(string audioID)
    {
        if (ContainsAudio(audioID))
        {
            return audioDictionary[audioID].GetID();
        }
        return audioID;
    }

    // 0xcdcda8
    public AudioClip GetClip(string audioID)
    {
        if (ContainsAudio(audioID))
        {
            return audioDictionary[audioID].GetClip();
        }
        return null;
    }

    // 0xce2d38
    public Coroutine FadeMixerGroup(string mixerGroup, float volume, float fadeTime)
    {
        return StartCoroutine(FadeMixerGroupRoutine(mixerGroup, volume, fadeTime));
    }

    // 0xce2d58, MoveNext 0xce2f7c
    private IEnumerator FadeMixerGroupRoutine(string mixerGroup, float volume, float fadeTime)
    {
        if (audioMixerGroupDictionary.ContainsKey(mixerGroup))
        {
            if (fadeTime > 0f)
            {
                float lerpValue = 0f;
                float startVolume = audioMixerGroupDictionary[mixerGroup].GetMixerGroupVolume();
                while (lerpValue < 1f)
                {
                    lerpValue += Time.deltaTime / fadeTime;
                    audioMixerGroupDictionary[mixerGroup].SetMixerGroupVolume(Mathf.Lerp(startVolume, volume, lerpValue));
                    yield return null;
                }
            }
            else
            {
                audioMixerGroupDictionary[mixerGroup].SetMixerGroupVolume(volume);
            }
        }
        else
        {
            Debug.LogWarning("Mixer Group " + mixerGroup + " missing");
        }
    }
}
