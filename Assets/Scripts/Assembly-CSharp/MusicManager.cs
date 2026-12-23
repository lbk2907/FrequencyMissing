using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [Serializable]
    public class MusicSettings
    {
        public string name;
        public AudioClip musicClip;
        public float volume;
        public float fadeTime = 1f;
        public bool savePlayTime = true;
        public bool bypassEffects;

        // 0xcf08e8, 0xcf08f0
        public float stopTime { get; private set; }

        // 0xcf08f8
        public void SetStopTime(float stopTime)
        {
            if (savePlayTime)
            {
                this.stopTime = stopTime;
            }
        }
    }

    public MusicSettings[] musicSettings;
    private string currentMusicID;
    private Dictionary<string, MusicSettings> musicSettingsDictionary = new Dictionary<string, MusicSettings>();
    private static MusicManager instance;

    // 0xcef5e0
    public static MusicManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Instantiate((GameObject)Resources.Load("MusicManager"), Vector3.zero, Quaternion.identity).GetComponent<MusicManager>();
                instance.Initialize();
                DontDestroyOnLoad(instance.gameObject);
                instance.gameObject.name = "MusicManager";
            }
            return instance;
        }
    }

    // 0xcf0604
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
    }

    // 0xcf0538
    public void Initialize()
    {
        foreach (MusicSettings settings in musicSettings)
        {
            musicSettingsDictionary.Add(settings.name, settings);
        }
        GetComponent<AudioSource>().loop = true;
    }

    // 0xcf06cc
    private void OnDestroy()
    {
        if (instance != null && instance == this)
        {
            instance = null;
        }
    }

    // 0xcef848
    public Coroutine SetMusicSettings(string musicID)
    {
        if (musicID == currentMusicID)
        {
            return null;
        }
        StopCoroutine("SetMusicSettingsRoutine");
        return StartCoroutine("SetMusicSettingsRoutine", musicID);
    }

    // 0xcf07b0, MoveNext 0xcf0924
    private IEnumerator SetMusicSettingsRoutine(string musicID)
    {
        bool isValid = musicSettingsDictionary.ContainsKey(musicID);
        MusicSettings musicSettings = isValid ? musicSettingsDictionary[musicID] : null;
        bool useSameClip = isValid && GetComponent<AudioSource>().clip == musicSettingsDictionary[musicID].musicClip;
        // one piece of music after another: fading out and fading in share the fade time
        float fadeStages = (isValid && musicSettingsDictionary[musicID].musicClip != null
            && GetComponent<AudioSource>().clip != null && !useSameClip) ? 2f : 1f;
        if (GetComponent<AudioSource>().clip == null)
        {
            GetComponent<AudioSource>().volume = 0f;
        }
        if (GetComponent<AudioSource>().clip != null && !useSameClip)
        {
            float lerpValue = 0f;
            float startVolume = GetComponent<AudioSource>().volume;
            while (lerpValue < 1f)
            {
                lerpValue += Time.deltaTime / ((isValid ? musicSettings.fadeTime : 0f) / fadeStages);
                GetComponent<AudioSource>().volume = Mathf.Lerp(startVolume, 0f, lerpValue);
                yield return null;
            }
            GetComponent<AudioSource>().volume = 0f;
            if (!useSameClip)
            {
                musicSettingsDictionary[currentMusicID].SetStopTime(GetComponent<AudioSource>().time);
            }
        }
        if (!useSameClip)
        {
            GetComponent<AudioSource>().Stop();
        }
        currentMusicID = musicID;
        if (isValid)
        {
            float lerpValue = 0f;
            float startVolume = GetComponent<AudioSource>().volume;
            GetComponent<AudioSource>().bypassEffects = musicSettingsDictionary[musicID].bypassEffects;
            GetComponent<AudioSource>().bypassListenerEffects = musicSettingsDictionary[musicID].bypassEffects;
            if (!useSameClip)
            {
                GetComponent<AudioSource>().clip = musicSettingsDictionary[musicID].musicClip;
                GetComponent<AudioSource>().Play();
                GetComponent<AudioSource>().time = musicSettingsDictionary[musicID].stopTime;
            }
            while (lerpValue < 1f)
            {
                lerpValue += Time.deltaTime / ((isValid ? musicSettings.fadeTime : 0f) / fadeStages);
                GetComponent<AudioSource>().volume = Mathf.Lerp(startVolume, musicSettingsDictionary[musicID].volume, lerpValue);
                yield return null;
            }
            GetComponent<AudioSource>().volume = musicSettingsDictionary[musicID].volume;
        }
        else
        {
            GetComponent<AudioSource>().clip = null;
        }
    }
}
