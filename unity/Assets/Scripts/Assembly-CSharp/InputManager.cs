using UnityEngine;

public class InputManager : MonoBehaviour
{
    public delegate void UpdateInputState(bool pressed, Vector2 position);

    public delegate void UpdateSuspensionState(bool state);

    public AudioBase pressAudio;
    public AudioBase releaseAudio;
    public AudioBase clickAudio;
    public AudioBase hoverAudio;
    public AudioBase loseHoverAudio;
    public AudioBase suspendedAudio;
    public LayerMask layerMask;
    public Transform cursor;
    public Camera defaultCamera;
    public Canvas dialogCamera;
    public float touchDownSuspendedModifier = 0.2f;
    public float suspendedDistanceThreshold;
    public float maxSuspendedVolume = 0.1f;
    public float suspensionFalloffSpeed = 0.3f;
    private int currentTouchID = -1;
    private InteractableBase currentInteractable;
    private InteractableBase lastInteractable;
    private bool touchDown;
    private bool touchUp;
    private bool touch;
    private bool suppressTouchUp;
    private float touchDownFail;
    private Vector2 currentPosition = Vector2.zero;
    private Vector2 lastPosition = Vector2.zero;
    private Vector2[] failLastPos = new Vector2[12];
    private static int mSuspended;
    private static bool skippableSetting;
    private static bool groupSkipSetting;
    private static bool firstTimeUnskippableSetting;

    // 0xce5c08
    public bool isTouching
    {
        get { return touch; }
    }

    // 0xce5c10, 0xcdacfc
    public static int suspended
    {
        get { return mSuspended; }
        set
        {
            int lastSuspended = mSuspended;
            mSuspended = value;
            if (lastSuspended != 0)
            {
                if (value <= 0)
                {
                    onUpdateSuspensionState?.Invoke(false);
                    instance.SuspensionBreak();
                }
            }
            else if (value > 0)
            {
                onUpdateSuspensionState?.Invoke(true);
                instance.SuspensionInitiate();
            }
        }
    }

    private static bool unskippable;

    // 0xce5db0, 0xce5df8
    public static bool isInDialog { get; private set; }

    private static bool forceSkip;
    private static bool autoSkip;

    // 0xcdcf98, 0xcdd0cc
    public static event UpdateInputState onUpdateInputState;

    // 0xce5e48, 0xce5f04
    public static event UpdateInputState onUpdatePixelInputState;

    // 0xce5fc0, 0xce607c
    public static event UpdateSuspensionState onUpdateSuspensionState;

    public static InputManager instance;

    // 0xce6138
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        mSuspended = 0;
        AdventureSettings settings = Resources.Load<AdventureSettings>("AdventureSettings");
        skippableSetting = settings.canSkip;
        groupSkipSetting = settings.groupSkip;
        firstTimeUnskippableSetting = settings.firstTimeUnskippable;
        Application.targetFrameRate = 60;
        suspendedDistanceThreshold *= Screen.height;
    }

    // 0xce62bc
    private void OnDestroy()
    {
        if (instance != this)
        {
            return;
        }
        instance = null;
    }

    // 0xce6368
    private void Update()
    {
        currentPosition = CalculateInput(false);
        HandleInput();
        float volume = Mathf.MoveTowards(suspendedAudio.GetVolume() + touchDownFail, 0f, suspensionFalloffSpeed * Time.deltaTime);
        suspendedAudio.SetVolume(Mathf.Clamp(volume, 0f, maxSuspendedVolume));
        ResetInput();
    }

    // 0xce5c58
    private void SuspensionInitiate()
    {
        suppressTouchUp = true;
        // PORT: Input.touches, with the mouse and keyboard fingers (PortInput)
        foreach (Touch currentTouch in PortInput.touches)
        {
            failLastPos[currentTouch.fingerId] = currentTouch.position;
        }
    }

    // 0xce5d34
    private void SuspensionBreak()
    {
        autoSkip = false;
        currentPosition = CalculateInput(true);
        HandleInput();
        ResetInput();
    }

    // 0xce68d4
    private void HandleInput()
    {
        Vector3 position = Vector3.zero;
        if (touch)
        {
            position = isInDialog ? (Vector3)currentPosition : defaultCamera.ScreenToWorldPoint(currentPosition);
            if (cursor != null)
            {
                cursor.position = position;
            }
            Collider2D hit = Physics2D.OverlapPoint(position, layerMask);
            currentInteractable = hit != null ? hit.GetComponent<InteractableBase>() : null;
            if (currentInteractable != lastInteractable)
            {
                if (lastInteractable != null && !lastInteractable.LoseHover() && currentInteractable == null)
                {
                    loseHoverAudio.Play();
                }
                if (currentInteractable != null && !currentInteractable.GetHover())
                {
                    hoverAudio.Play();
                }
            }
        }
        onUpdateInputState?.Invoke(touch, position);
        onUpdatePixelInputState?.Invoke(touch, currentPosition);
        if (touchDown && currentInteractable == null)
        {
            pressAudio.Play();
        }
        if (touchUp)
        {
            if (currentInteractable != null)
            {
                clickAudio.Play();
                currentInteractable.Trigger();
            }
            else if (!suppressTouchUp)
            {
                // an empty analytics call stood here
                _ = AnalyticsManager.Instance;
                releaseAudio.Play();
            }
            currentInteractable = null;
        }
    }

    // 0xce6438
    private Vector2 CalculateInput(bool fromSuspensionRemoval = false)
    {
        touch = false;
        Vector2 position = Vector2.zero;
        lastPosition = currentPosition;
        bool touchFound = false;
        // PORT: Input.touches, with the mouse and keyboard fingers (PortInput)
        Touch[] touches = PortInput.touches;
        for (int i = 0; i < touches.Length; i++)
        {
            Touch currentTouch = touches[i];
            bool accepted = false;
            if (currentTouch.phase == TouchPhase.Began)
            {
                if (currentTouchID < 0 && (isInDialog || suspended < 1))
                {
                    accepted = true;
                }
                else
                {
                    touchDownFail += 1f;
                    // an empty analytics call stood here
                    _ = AnalyticsManager.Instance;
                    failLastPos[currentTouch.fingerId] = currentTouch.position;
                }
            }
            // when the suspension ends, a finger that is still down counts as a new touch
            if (!accepted && !touchFound && fromSuspensionRemoval
                && currentTouch.phase != TouchPhase.Canceled && currentTouch.phase != TouchPhase.Ended)
            {
                accepted = true;
            }
            if (accepted)
            {
                touchDown = true;
                currentTouchID = currentTouch.fingerId;
                touchFound = true;
            }
            if (currentTouch.fingerId == currentTouchID)
            {
                // the original compares a distance with the number of suspensions here
                if (currentTouch.phase == TouchPhase.Canceled || currentTouch.phase == TouchPhase.Ended
                    || (!isInDialog && suspendedDistanceThreshold < suspended))
                {
                    touchUp = true;
                    currentTouchID = -1;
                    lastPosition = position;
                }
                else
                {
                    position = currentTouch.position;
                    touch = true;
                    if (accepted)
                    {
                        lastPosition = position;
                    }
                }
            }
            else
            {
                Vector2 delta = failLastPos[currentTouch.fingerId] - currentTouch.position;
                if (currentTouch.phase != TouchPhase.Canceled && currentTouch.phase != TouchPhase.Ended)
                {
                    // an empty analytics call stood here
                    _ = AnalyticsManager.Instance;
                    if (delta.magnitude > suspendedDistanceThreshold)
                    {
                        failLastPos[currentTouch.fingerId] = currentTouch.position;
                        touchDownFail += (delta.magnitude - suspendedDistanceThreshold) * touchDownSuspendedModifier * Time.deltaTime;
                    }
                }
            }
        }
        return position;
    }

    // 0xce6d48
    private void ResetInput()
    {
        lastInteractable = currentInteractable;
        touchDown = false;
        touchUp = false;
        suppressTouchUp = false;
        touchDownFail = 0f;
    }

    // 0xce6d60
    public static void SetDialogState(bool state)
    {
        onUpdateSuspensionState?.Invoke(!state);
        isInDialog = state;
        if (state)
        {
            instance.SuspensionBreak();
        }
    }

    // 0xce1a90: three fingers down skips a line
    public static bool GetSkipInput(bool actlineUnseen = false)
    {
        if (forceSkip)
        {
            forceSkip = false;
            return true;
        }
        if (firstTimeUnskippableSetting && actlineUnseen)
        {
            autoSkip = false;
            return false;
        }
        if (unskippable)
        {
            return false;
        }
        if (autoSkip)
        {
            return true;
        }
        bool skip = false;
        if (skippableSetting && Input.touchCount == 3)
        {
            foreach (Touch currentTouch in Input.touches)
            {
                if (currentTouch.phase == TouchPhase.Began)
                {
                    skip = true;
                    if (groupSkipSetting)
                    {
                        autoSkip = true;
                    }
                }
            }
        }
        // PORT: Enter is the three-finger tap
        if (skippableSetting && PortInput.SkipPressed)
        {
            skip = true;
            if (groupSkipSetting)
            {
                autoSkip = true;
            }
        }
        return skip;
    }

    // 0xcdf048
    public static void ForceSkipInput()
    {
        forceSkip = true;
    }

    // 0xcdbea0
    public Vector2 GetTouchDelta()
    {
        return currentPosition - lastPosition;
    }

    // 0xcddc7c
    public void SetUnskippable(bool value)
    {
        unskippable = value;
        autoSkip = false;
    }
}
