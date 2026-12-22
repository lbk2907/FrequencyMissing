using UnityEngine;

public class TouchGameObjectStateSubscriber : MonoBehaviour
{
    public Canvas targetCamera;

    // 0xcf37a8
    private void Awake()
    {
        InputManager.onUpdatePixelInputState += UpdateComponents;
    }

    // 0xcf3828
    private void OnDestroy()
    {
        InputManager.onUpdatePixelInputState -= UpdateComponents;
    }

    // 0xcf38a8
    private void UpdateComponents(bool touchState, Vector2 position)
    {
        gameObject.SetActive(touchState);
        transform.position = position;
    }
}
