using UnityEngine;

public class Character : MonoBehaviour
{
    public string characterName;
    private Transform ownTransform;

    // 0xce336c
    private void Awake()
    {
        ownTransform = transform;
    }

    // 0xce3390
    public void SetPosition(Vector3 position)
    {
        ownTransform.position = position;
    }

    // 0xce33a8
    public Vector3 GetPosition()
    {
        return ownTransform.position;
    }
}
