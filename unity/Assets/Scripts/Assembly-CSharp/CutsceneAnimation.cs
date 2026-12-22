using UnityEngine;

public class CutsceneAnimation : CutsceneBase
{
    public Animator animator;
    public float animationLength;
    public string animationID;
    public float crossfadeTime;

    // 0xcdf7f0
    private void Awake()
    {
        length = animationLength;
    }

    // 0xcdf7fc
    public override void Play()
    {
        if (crossfadeTime > 0f)
        {
            animator.CrossFade(animationID, crossfadeTime);
        }
        else
        {
            animator.Play(animationID);
        }
    }
}
