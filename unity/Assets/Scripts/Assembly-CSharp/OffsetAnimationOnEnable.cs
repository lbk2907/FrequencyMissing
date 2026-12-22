using UnityEngine;

public class OffsetAnimationOnEnable : MonoBehaviour
{
    public Animator animator;
    public float offset;
    public float speed = 1f;
    public string animationState;

    // 0xcf3414
    private void OnEnable()
    {
        animator.speed = speed;
        animator.Play(animationState, 0, offset);
    }
}
