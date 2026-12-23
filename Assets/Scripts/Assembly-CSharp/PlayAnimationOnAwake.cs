using UnityEngine;

public class PlayAnimationOnAwake : MonoBehaviour
{
    public Animator animator;
    public float animationLength;
    public string animationID;
    public float crossfadeTime;

    // 0xcf3464
    private void OnEnable()
    {
        Play();
    }

    // 0xcf3468
    public void Play()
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
