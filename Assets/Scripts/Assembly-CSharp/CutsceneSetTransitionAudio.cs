public class CutsceneSetTransitionAudio : CutsceneBase
{
    public string audioBaseString;

    // 0xce0958
    public override void Initialize()
    {
        length = 0.1f;
    }

    // 0xce0968
    public override void Play()
    {
        LocationManager.instance.SetTransitionAudio(audioBaseString);
    }
}
