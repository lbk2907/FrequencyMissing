using UnityEngine;

public class InteractableInteractionBase : InteractableBase
{
    public float touchDelay;
    public float highlightedRadiusFactor = 1.25f;
    protected float originalRadius;
    protected SpriteRenderer[] interactableSprites;
    protected AudioBase[] interactableAudio;
    protected HighlightSubscriber highlightSubscriber;

    // 0xce70d4, 0xce70dc
    public bool interactableState { get; protected set; }

    // 0xce70e4, 0xce70ec
    public CircleCollider2D interactableCircCollider { get; protected set; }

    // 0xce70f4
    private void Awake()
    {
        interactableState = true;
        Transform highlight = Instantiate((GameObject)Resources.Load("HighlightPrefab")).transform;
        highlight.parent = transform;
        highlight.localPosition = Vector3.forward * -0.5f;
        highlight.localRotation = Quaternion.identity;
        highlightSubscriber = highlight.GetComponent<HighlightSubscriber>();
        interactableSprites = GetComponentsInChildren<SpriteRenderer>(true);
        interactableCircCollider = GetComponent<CircleCollider2D>();
        interactableAudio = GetComponentsInChildren<AudioBase>(true);
        highlightSubscriber.SetTouchDelay(touchDelay);
        highlight.localScale = Vector3.one * (interactableCircCollider.radius * 2f);
        originalRadius = interactableCircCollider.radius;
    }

    // 0xce7414
    public override bool GetHover()
    {
        highlightSubscriber.SetScale(highlightedRadiusFactor);
        interactableCircCollider.radius = originalRadius * highlightedRadiusFactor;
        return false;
    }

    // 0xce7454
    public override bool LoseHover()
    {
        highlightSubscriber.SetScale(1f);
        interactableCircCollider.radius = originalRadius;
        return false;
    }
}
