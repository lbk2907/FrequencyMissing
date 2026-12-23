using UnityEngine;

public class InteractableTutorialInteraction : InteractableInteractionBase
{
    public WorldTutorialBossPuzzle tutorialPuzzle;
    public float positionDistance = 2.5f;
    private bool wasLastPressed;
    private bool isSubscribed;

    // 0xcf3128
    private void Start()
    {
        if (!isSubscribed)
        {
            InputManager.onUpdateInputState += UpdatePosition;
            isSubscribed = true;
        }
    }

    // 0xcf31b4
    private void OnDestroy()
    {
        if (isSubscribed)
        {
            InputManager.onUpdateInputState -= UpdatePosition;
            isSubscribed = false;
        }
    }

    // 0xcf323c
    private void UpdatePosition(bool pressed, Vector2 position)
    {
        if (pressed && !wasLastPressed)
        {
            transform.position = new Vector3(position.x + (position.x > 0f ? -positionDistance : positionDistance), Mathf.Clamp(position.y, -3f, 3f), 0f);
        }
        wasLastPressed = pressed;
    }

    // 0xcf32d0
    public override void Trigger()
    {
        LoseHover();
        highlightSubscriber.SetAlpha(0f);
        tutorialPuzzle.SetFinished();
    }

    // 0xcf3310
    public override bool GetHover()
    {
        tutorialPuzzle.SetHoverState(true);
        return base.GetHover();
    }

    // 0xcf3330
    public override bool LoseHover()
    {
        tutorialPuzzle.SetHoverState(false);
        return base.LoseHover();
    }
}
