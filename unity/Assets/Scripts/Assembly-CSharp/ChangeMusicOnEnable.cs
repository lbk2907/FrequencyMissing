using UnityEngine;

[RequireComponent(typeof(ConditionSubscriber))]
public class ChangeMusicOnEnable : MonoBehaviour
{
    public string musicSetting;
    private ConditionSubscriber conditionSubscriber;

    // 0xce31d4
    private void Awake()
    {
        conditionSubscriber = GetComponent<ConditionSubscriber>();
    }

    // 0xce322c
    private void Start()
    {
        if (conditionSubscriber == null || conditionSubscriber.isInitialized)
        {
            MusicManager.Instance.SetMusicSettings(musicSetting);
        }
    }

    // 0xce32c8
    private void OnEnable()
    {
        if (conditionSubscriber == null || conditionSubscriber.isInitialized)
        {
            MusicManager.Instance.SetMusicSettings(musicSetting);
        }
    }
}
