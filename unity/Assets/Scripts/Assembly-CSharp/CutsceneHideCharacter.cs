using UnityEngine;

public class CutsceneHideCharacter : CutsceneBase
{
    private CharacterManager characterManager;

    // 0xce0688
    public override void Initialize()
    {
        characterManager = FindObjectOfType<CharacterManager>();
        length = 0.5f;
    }

    // 0xce070c
    public override void Play()
    {
        characterManager.Hide(false);
    }
}
