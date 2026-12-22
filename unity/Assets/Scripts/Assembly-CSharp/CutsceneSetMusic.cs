public class CutsceneSetMusic : CutsceneBase
{
    public string targetSettings;

    // 0xce091c
    public override void Initialize()
    {
        length = 1f;
    }

    // 0xce0928
    public override void Play()
    {
        MusicManager.Instance.SetMusicSettings(targetSettings);
    }
}
