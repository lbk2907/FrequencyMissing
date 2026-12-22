using UnityEngine;

public class InteractableBase : MonoBehaviour
{
    // 0xce70c0
    public virtual void Trigger()
    {
    }

    // 0xce70c4: true when it has played its own sound
    public virtual bool GetHover()
    {
        return false;
    }

    // 0xce70cc: true when it has played its own sound
    public virtual bool LoseHover()
    {
        return false;
    }
}
