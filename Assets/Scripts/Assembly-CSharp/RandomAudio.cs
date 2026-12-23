using UnityEngine;

public class RandomAudio : MonoBehaviour
{
    public AudioClip[] clips;

    // 0xcda308
    private void Start()
    {
        OnPlayAudio();
    }

    // 0xcda30c
    private void OnPlayAudio()
    {
        GetComponent<AudioSource>().clip = clips[Random.Range(0, clips.Length)];
        GetComponent<AudioSource>().Play();
    }

    // 0xcda3bc
    private void Update()
    {
        if (!GetComponent<AudioSource>().isPlaying)
        {
            OnPlayAudio();
        }
    }
}
