using System.Collections;
using UnityEngine;

public class RandomAmbience : MonoBehaviour
{
    public AudioClip[] clips;
    public float minTimeInterval;
    public float maxTimeInterval;
    public float minPanInterval = -1f;
    public float maxPanInterval = 1f;
    public float minVolInterval;
    public float maxVolInterval = 1f;
    public float minPitchInterval = 1f;
    public float maxPitchInterval = 1f;
    private float playTimer;
    private float panLevel;
    private float volLevel;
    private float pitchLevel;
    private AudioClip intervalClip;

    // 0xcd9f7c
    private void OnEnable()
    {
        StartCoroutine("PlayInterval");
    }

    // 0xcd9fc8
    public AudioClip PickSound()
    {
        return clips[Random.Range(0, clips.Length)];
    }

    // 0xcda008, MoveNext 0xcda0c4
    private IEnumerator PlayInterval()
    {
        intervalClip = PickSound();
        playTimer = Random.Range(minTimeInterval, maxTimeInterval) + intervalClip.length;
        panLevel = Random.Range(minPanInterval, maxPanInterval);
        volLevel = Random.Range(minVolInterval, maxVolInterval);
        pitchLevel = Random.Range(minPitchInterval, maxPitchInterval);
        GetComponent<AudioSource>().clip = intervalClip;
        GetComponent<AudioSource>().panStereo = panLevel;
        GetComponent<AudioSource>().volume = volLevel;
        GetComponent<AudioSource>().pitch = pitchLevel;
        GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(playTimer);
        StartCoroutine("PlayInterval");
    }
}
