using UnityEngine;

/// <summary>Empty in this version of the game: every call does nothing and nothing is sent anywhere.</summary>
public class AnalyticsManager : MonoBehaviour
{
    public bool analyticsActive = true;
    public string iosFlurryAPIKey = "23TKMGF9YKTTSQNZT98W";
    public string androidFlurryAPIKey = "V9N4KCWRYYYDYSPVKPB7";
    private static AnalyticsManager instance;

    // 0xcdaaa4
    public static AnalyticsManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Instantiate((GameObject)Resources.Load("AnalyticsManager"), Vector3.zero, Quaternion.identity).GetComponent<AnalyticsManager>();
                instance.Initialize();
                DontDestroyOnLoad(instance.gameObject);
                instance.gameObject.name = "AnalyticsManager";
            }
            return instance;
        }
    }

    // 0xce0f24
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
    }

    // 0xce0fec
    private void OnDestroy()
    {
        if (instance != null && instance == this)
        {
            instance = null;
        }
    }

    // 0xce0f20
    public void Initialize()
    {
    }

    // 0xce10d0
    private void Update()
    {
    }

    // 0xce10d4
    public void AddDragDistance(float distanceToAdd)
    {
    }

    // 0xce10d8
    public void AddDialogDragDistance(float distanceToAdd)
    {
    }

    // 0xce10dc
    public void RegisterPressedInteraction()
    {
    }

    // 0xce10e0
    public void RegisterRepeatedPressedInteraction()
    {
    }

    // 0xce10e4
    public void RegisterPressedDialogButton()
    {
    }

    // 0xce10e8
    public void RegisterRepeatedPressedDialogButton()
    {
    }

    // 0xce10ec
    public void RegisterNoninteractiveRelease()
    {
    }

    // 0xce10f0
    public void RegisterNoninteractiveDialogRelease()
    {
    }

    // 0xce10f4
    public void RegisterSuspendedPress()
    {
    }

    // 0xce10f8
    public void AddSuspendedDragDistance(float distanceToAdd)
    {
    }

    // 0xcdacf8
    public void LogEvent(string eventString, bool timed = false)
    {
    }

    // 0xce10fc
    public void LogEvent(string eventString, string parameterName, string parameterValue, bool timed = false)
    {
    }

    // 0xcdce34
    public void StopTimedEvent(string eventString)
    {
    }

    // 0xcdaea0
    public void StopTimedEvent(string eventString, string parameterName, string parameterValue)
    {
    }

    // 0xce1100
    public void LogCritPath(string eventString)
    {
    }
}
