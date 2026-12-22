using UnityEngine;

public class CutsceneStopAudio : CutsceneBase
{
    public AudioBase audioBase;
    public string audioBaseString;

    // 0xce0dd0
    public override void Initialize()
    {
        if (audioBase == null)
        {
            audioBase = AudioManager.instance.GetAudio(audioBaseString);
        }
        length = 0f;
    }

    // 0xce0e80
    public override void Play()
    {
        audioBase.Stop();
    }
}
