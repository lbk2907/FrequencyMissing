using UnityEngine;

public class CutsceneSetAnimatorSpeed : CutsceneBase
{
    public Animator animator;
    public float animatorSpeed;

    // 0xce08e4
    private void Awake()
    {
        length = 0.05f;
    }

    // 0xce08f4
    public override void Play()
    {
        animator.speed = animatorSpeed;
    }
}
