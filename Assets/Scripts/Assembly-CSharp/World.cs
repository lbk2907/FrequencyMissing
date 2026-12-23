using UnityEngine;

public class World : BaseBehaviour
{
    public Location[] locations;

    // 0xcea470
    public WorldData GetWorldData()
    {
        LocationData[] locationData = new LocationData[locations.Length];
        for (int i = 0; i < locationData.Length; i++)
        {
            locationData[i] = locations[i].GetLocationData();
        }
        WorldData data = ScriptableObject.CreateInstance<WorldData>();
        data.Initialize(id, locationData);
        return data;
    }
}
