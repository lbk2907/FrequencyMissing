using System;
using UnityEngine;

public class ConditionSubscriber : MonoBehaviour
{
    [Serializable]
    public class ConditionSubscriberInfo
    {
        public string conditionID;
        public bool evaluationState;

        // 0xce4264
        public bool Evaluate()
        {
            return LocationManager.instance.GetCondition(conditionID) == evaluationState;
        }
    }

    public ConditionSubscriberInfo[] conditions;

    // 0xce4064, 0xce406c
    public bool isInitialized { get; private set; }

    // 0xce4074
    private void Awake()
    {
        LocationManager.onUpdateCondition += HandleOnUpdateCondition;
    }

    // 0xce40f4
    private void Start()
    {
        HandleOnUpdateCondition("", false);
        isInitialized = true;
    }

    // 0xce417c
    public void OnDestroy()
    {
        LocationManager.onUpdateCondition -= HandleOnUpdateCondition;
    }

    // 0xce4140
    private void HandleOnUpdateCondition(string condition = "", bool state = false)
    {
        gameObject.SetActive(Evaluate());
    }

    // 0xce41fc
    public bool Evaluate()
    {
        for (int i = 0; i < conditions.Length; i++)
        {
            if (!conditions[i].Evaluate())
            {
                return false;
            }
        }
        return true;
    }
}
