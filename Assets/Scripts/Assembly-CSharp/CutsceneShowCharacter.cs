using UnityEngine;

public class CutsceneShowCharacter : CutsceneBase
{
    public string characterName;
    private CharacterManager characterManager;

    // 0xce0ca0
    public override void Initialize()
    {
        characterManager = FindObjectOfType<CharacterManager>();
        length = 0.5f;
    }

    // 0xce0d24
    public override void Play()
    {
        characterManager.Show(characterName);
    }
}
