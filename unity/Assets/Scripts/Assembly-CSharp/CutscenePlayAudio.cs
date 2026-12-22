using UnityEngine;

public class CutscenePlayAudio : CutsceneBase
{
    public AudioBase audioBase;
    public string audioBaseString;

    // 0xce07cc
    public override void Initialize()
    {
        if (audioBase == null)
        {
            audioBase = AudioManager.instance.GetAudio(audioBaseString);
        }
        if (audioBase != null)
        {
            length = audioBase.GetLength();
        }
    }

    // 0xce08c0
    public override void Play()
    {
        audioBase.Play();
    }
}
