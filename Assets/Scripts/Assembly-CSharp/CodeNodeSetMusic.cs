using UnityEngine;

public class CodeNodeSetMusic : CodeNodeTarget
{
    public string targetSettings;
    private MusicManager musicManager;

    // 0xcded48
    private void Start()
    {
        musicManager = FindObjectOfType<MusicManager>();
    }

    // 0xcdedc0
    public override Coroutine Play()
    {
        musicManager.SetMusicSettings(targetSettings);
        return null;
    }
}
