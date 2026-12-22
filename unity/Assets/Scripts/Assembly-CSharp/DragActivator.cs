using UnityEngine;

public class DragActivator : MonoBehaviour
{
    public bool deactivateHighlights;
    public float timeThreshold = 0.25f;
    public float distanceThreshold = 0.1f;
    public GameObject targetAudioGO;
    public InteractablePlayInteraction targetCollider;
    private float currentTime;
    private float currentDistance;
    private Vector2 lastPosition;
    private bool lastTouched;

    // 0xcf2674
    private void Awake()
    {
        InputManager.onUpdateInputState += AddDragDelta;
    }

    // 0xcf26f4
    private void Start()
    {
        if (deactivateHighlights)
        {
            foreach (HighlightSubscriber highlight in GetComponentsInChildren<HighlightSubscriber>(true))
            {
                highlight.gameObject.SetActive(false);
            }
        }
    }

    // 0xcf27a8
    private void OnDestroy()
    {
        InputManager.onUpdateInputState -= AddDragDelta;
    }

    // 0xcf2828
    private void AddDragDelta(bool inputState, Vector2 position)
    {
        if (!gameObject.activeInHierarchy)
        {
            return;
        }
        if (inputState)
        {
            currentTime += Time.deltaTime;
            if (lastTouched)
            {
                currentDistance += Vector2.Distance(position, lastPosition);
            }
            else
            {
                currentDistance = 0f;
            }
        }
        else
        {
            currentTime = 0f;
            currentDistance = 0f;
        }
        SetState(currentTime >= timeThreshold && currentDistance >= distanceThreshold);
        lastPosition = position;
        lastTouched = inputState;
    }

    // 0xcf2954
    private void SetState(bool state)
    {
        if (targetAudioGO != null)
        {
            targetAudioGO.SetActive(state);
        }
        if (state && targetCollider.interactableState)
        {
            CodeNodeStartAct.inputTouching = true;
            targetCollider.interactableCircCollider.enabled = true;
        }
        else
        {
            if (targetCollider.interactableState)
            {
                CodeNodeStartAct.inputTouching = false;
            }
            targetCollider.interactableCircCollider.enabled = false;
        }
    }
}
