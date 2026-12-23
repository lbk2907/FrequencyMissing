using UnityEngine;

public class HighlightSubscriber : MonoBehaviour
{
    public SpriteRenderer highlightRenderer;
    public AnimationCurve visibilityCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
    private float touchDelay;
    private bool pressed;
    private Vector2 position = Vector2.zero;
    private Transform ownTransform;
    private float strength;
    private float initialScale = 1f;
    private float touchTime;

    // 0xce5720
    private void Start()
    {
        ownTransform = transform;
        InputManager.onUpdateInputState += UpdatePosition;
        initialScale = ownTransform.localScale.x;
    }

    // 0xce57d4
    private void OnDestroy()
    {
        InputManager.onUpdateInputState -= UpdatePosition;
    }

    // 0xce584c
    private void LateUpdate()
    {
        float targetStrength = 0f;
        if (pressed)
        {
            touchTime += Time.deltaTime;
            if (touchTime >= touchDelay)
            {
                targetStrength = visibilityCurve.Evaluate(Vector2.Distance(position, ownTransform.position));
            }
        }
        else
        {
            touchTime = 0f;
        }
        strength = Mathf.Lerp(strength, targetStrength, Time.deltaTime * 14f);
        highlightRenderer.color = new Color(1f, 1f, 1f, strength);
    }

    // 0xce5984
    private void UpdatePosition(bool pressed, Vector2 position)
    {
        this.pressed = pressed;
        this.position = position;
    }

    // 0xce5990
    public void SetScale(float scale)
    {
        ownTransform.localScale = Vector3.one * scale * initialScale;
    }

    // 0xce5a1c
    public void SetTouchDelay(float touchDelay)
    {
        this.touchDelay = touchDelay;
    }

    // 0xce5a24
    public void SetAlpha(float alpha)
    {
        strength = alpha;
        highlightRenderer.color = new Color(1f, 1f, 1f, alpha);
    }
}
