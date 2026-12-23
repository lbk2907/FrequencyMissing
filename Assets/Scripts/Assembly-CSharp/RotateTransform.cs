using UnityEngine;

public class RotateTransform : MonoBehaviour
{
    public Vector3 rotationSpeed = Vector3.forward * 0.5f;

    // 0xcf34b8
    private void LateUpdate()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
