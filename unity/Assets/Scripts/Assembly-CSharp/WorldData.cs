using System;

[Serializable]
public class WorldData : InclusiveBase
{
    public LocationData[] locations;

    // 0xce91f0
    public void Initialize(int id, LocationData[] locations)
    {
        Initialize(id);
        this.locations = locations;
    }
}
