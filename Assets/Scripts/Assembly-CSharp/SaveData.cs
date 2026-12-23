using System;
using UnityEngine;

public class SaveData : ScriptableObject
{
    [Serializable]
    public class SaveCondition
    {
        public string id;
        public bool state;

        // 0xcee4a4
        public SaveCondition(string id, bool state)
        {
            this.id = id;
            this.state = state;
        }
    }

    public string currentLocation;
    public SaveCondition[] conditions;
    public bool completed;
}
