using UnityEngine;

public class CutsceneBase : MonoBehaviour
{
    public float time;

    // 0xce404c, 0xce4054
    public float length { get; protected set; }

    // 0xce405c
    public virtual void Initialize()
    {
    }

    // 0xce4060
    public virtual void Play()
    {
    }
}
